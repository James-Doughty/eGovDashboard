using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using DI = DependencyInjection;

namespace BusinessObjectLayer
{
    [DI.Ignore(true)]
    [ExcludeFromCodeCoverage]
    public static class DependencyInjection
    {
        public static void Injection(IServiceCollection services)
        {
            services.AddTransient<MailKit.Net.Smtp.ISmtpClient, MailKit.Net.Smtp.SmtpClient>();
            HttpClientUtility.DependencyInjection.Injection(services);
            TerminalDeviceLayer.DependencyInjection.Injection(services);
            DataAccessLayer.DependencyInjection.Injection(services);
            DI.DependencyInjection.Inject(services, System.Reflection.Assembly.GetExecutingAssembly());
            Model.DependencyInjection.Injection(services);
        }
    }
}
