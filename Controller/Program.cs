/*
 * IN ORDER TO GET THE URLS WITH TOKEN TO WORK YOU MUST RUN THE SCRIPT 
 * Set-ItemProperty -Path HKLM:\System\CurrentControlSet\Services\HTTP\Parameters -Name UrlSegmentMaxLength -Value 2000 -Type "Dword"
 * https://learn.microsoft.com/en-us/archive/blogs/amyd/response-400-bad-request-on-long-url
 */
using Controller;
using Microsoft.AspNetCore.Authentication;
using NSwag;
using Microsoft.IdentityModel.Logging;
using Serilog;
using BusinessObjectLayer.Security.JWT;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Protocols;
using System.Reflection;

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Add services to the container.

    builder.Services.AddControllers().AddNewtonsoftJson();
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();

    var config = new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddEnvironmentVariables()
                    .Build();
    builder.Services.AddHttpClient();
    builder.Services.AddHttpContextAccessor();
    BusinessObjectLayer.DependencyInjection.Injection(builder.Services);
    builder.Services.Configure<Model.ConnectionStrings>((c) =>
    config.GetSection("ConnectionStrings").Bind(c));
    builder.Services.Configure<Model.AuthenticationConfiguration.Authentication>((c) =>
    config.GetSection("Authentication").Bind(c)
    );
    builder.Services.Configure<Model.EmailConfiguration>((c) =>
    config.GetSection("EmailConfiguration").Bind(c));

    builder.Services.Configure<Model.Egov_Configuration>((c) =>
    config.GetSection("Egov").Bind(c));

    builder.Services.AddSingleton<MediatR.IMediator, MediatR.Mediator>().AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

    builder.Services.AddMemoryCache();

    builder.Services.AddSingleton<IConfigurationManager<OpenIdConnectConfiguration>>(provider =>
    {
        var configuration = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<Model.AuthenticationConfiguration.Authentication>>().Value;
        var openIdConfigUrl = $"https://login.microsoftonline.com/{configuration.Azure_Configuration.TenantId}/v2.0/.well-known/openid-configuration";

        // Pass the URL and retrievers to the ConfigurationManager
        return new ConfigurationManager<OpenIdConnectConfiguration>(
            openIdConfigUrl,
            new OpenIdConnectConfigurationRetriever(),
            new HttpDocumentRetriever());
    });

    builder.Services.AddTransient<IAzure_OpenId, Azure_OpenId>();

    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(
            policy => policy.WithOrigins("https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .SetIsOriginAllowed(_ => true));
    });

    // Add Serilog as a logging provider
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(config)
        .CreateLogger();

    builder.Services.AddLogging(x =>
    {
        x.ClearProviders();
        x.AddSerilog(dispose: true);
    });

    builder.Host.UseSerilog((ctx, lc) => lc
        .WriteTo.Console()
        .ReadFrom.Configuration(ctx.Configuration));

    ConfigureServices(builder.Services, config);

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        IdentityModelEventSource.ShowPII = true;

        // additions for OpenAPI and SwaggerUI
        app.UseOpenApi((config) => config.Path = "/swagger/v1/swagger.json");
        app.UseSwaggerUi(settings =>
        {
            settings.CustomJavaScriptPath = "Interceptor.js";
        });

        app.UseDeveloperExceptionPage();
    }

    app.UseRouting();
    app.UseCors();
    app.UseStaticFiles(new StaticFileOptions
    {
        ServeUnknownFileTypes = true,
        DefaultContentType = "text/css"
    });

    //app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();


    app.MapControllers();

    app.MapHub<Transaction_Hub>("api/transactionhub");

    app.UseForwardedHeaders();

    app.UseSerilogRequestLogging();

    app.Run();

    void ConfigureServices(IServiceCollection services, IConfigurationRoot configuration)
    {
        services.AddSignalR();
        services.AddAuthentication()
        .AddScheme<AuthenticationSchemeOptions, BearerAuthenticationHandler>("Bearer", null)
        .AddScheme<AuthenticationSchemeOptions, CaptchaAuthenticationHandler>("Captcha", null);

        services.AddOpenApiDocument(document =>
        {
            document.AddSecurity("azure_bearer", Enumerable.Empty<string>(), new NSwag.OpenApiSecurityScheme
            {
                Type = NSwag.OpenApiSecuritySchemeType.OAuth2,
                Description = "Azure authentication",
                Flow = NSwag.OpenApiOAuth2Flow.Implicit,
                Flows = new NSwag.OpenApiOAuthFlows()
                {
                    Implicit = new NSwag.OpenApiOAuthFlow()
                    {
                        AuthorizationUrl = $"https://login.microsoftonline.com/{configuration["Authentication:Azure_Configuration:TenantId"]}/oauth2/v2.0/authorize",
                        TokenUrl = $"https://login.microsoftonline.com/{configuration["Authentication:Azure_Configuration:TenantId"]}/oauth2/v2.0/token",
                        Scopes = new Dictionary<string, string>
                                        {
                                        { $"api://{configuration["Authentication:Azure_Configuration:ClientId"]}/User", "read the api" }
                                        }
                    },
                }
            });

            document.OperationProcessors.Add(new NSwag.Generation.Processors.Security.AspNetCoreOperationSecurityScopeProcessor("azure_bearer"));

            document.AddSecurity("google_bearer", Enumerable.Empty<string>(), new NSwag.OpenApiSecurityScheme
            {
                Type = NSwag.OpenApiSecuritySchemeType.OAuth2,
                Description = "Google authentication",
                Flow = NSwag.OpenApiOAuth2Flow.Implicit,
                Flows = new NSwag.OpenApiOAuthFlows()
                {
                    Implicit = new NSwag.OpenApiOAuthFlow()
                    {
                        AuthorizationUrl = "https://accounts.google.com/o/oauth2/v2/auth",
                        TokenUrl = "https://www.googleapis.com/oauth2/v4/token",
                        Scopes = new Dictionary<string, string>
                        {
                        { "openid", "OpenID" }
                        }
                    }
                }
            });

            document.OperationProcessors.Add(new NSwag.Generation.Processors.Security.AspNetCoreOperationSecurityScopeProcessor("google_bearer"));


            document.AddSecurity("Basic", Enumerable.Empty<string>(), new OpenApiSecurityScheme
            {
                Type = OpenApiSecuritySchemeType.Basic,
                Name = "Authorization",
                In = OpenApiSecurityApiKeyLocation.Header,
                Description = "Provide Basic Authentication"
            });

            document.OperationProcessors.Add(new NSwag.Generation.Processors.Security.AspNetCoreOperationSecurityScopeProcessor("Basic"));
        });
    }
    Log.Information("Application Started");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shut down complete");
    Log.CloseAndFlush();
}