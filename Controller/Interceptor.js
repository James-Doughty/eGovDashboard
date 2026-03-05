
function requestInterceptor(request) {
    console.log(request);
    if (request.headers.Authorization) {
        if (localStorage.getItem("Authorization") != null) {
            request.headers.Authorization = localStorage.getItem("Authorization");
        }
        console.log(request, localStorage.getItem("Authorization"));
    }
    return request;
};

function responseInterceptor(response) {
    console.log(response);
    if (response.ok) {
        if (response.headers.authorization) {
            localStorage.setItem("Authorization", response.headers.authorization);
        }
    }
    return response;
};

window.addEventListener("load", (event) => {
    localStorage.removeItem("Authorization");
    var url = window.location.search.match(/url=([^&]+)/);
    if (url && url.length > 1) {
        url = decodeURIComponent(url[1]);
    } else {
        url = undefined;
    }
    var urls = [{ "url": "/swagger/v1/swagger.json", "name": "v1" }];

    const disableTryItOutPlugin = function () {
        return {
            statePlugins: {
                spec: {
                    wrapSelectors: {
                        allowTryItOutFor: function () {
                            return function () {
                                return true;
                            }
                        }
                    }
                }
            }
        }
    }
    // Build a system
    var ui = SwaggerUIBundle({
        url: url,
        urls: urls,
        validatorUrl: null,
        oauth2RedirectUrl: window.location.origin + "/swagger/oauth2-redirect.html",
        requestInterceptor: requestInterceptor,
        responseInterceptor: responseInterceptor,
        docExpansion: "none",
        operationsSorter: "none",
        defaultModelsExpandDepth: 1,
        defaultModelExpandDepth: 1,
        tagsSorter: "none",

        dom_id: '#swagger-ui',
        deepLinking: true,
        presets: [
            SwaggerUIBundle.presets.apis,
            SwaggerUIStandalonePreset
        ],
        plugins: [
            SwaggerUIBundle.plugins.DownloadUrl,
            disableTryItOutPlugin
        ],
        layout: "StandaloneLayout"
    });

    if ("5ac3e43b-b6ed-48cf-8c6b-02356f1646e7") {
        ui.initOAuth({
            clientId: "5ac3e43b-b6ed-48cf-8c6b-02356f1646e7",
            clientSecret: "client_secret",
            realm: "realm",
            appName: "swagger-ui-client",
            scopeSeparator: " ",
            scopes: [],
            additionalQueryStringParams: {},
            usePkceWithAuthorizationCodeGrant: false
        });
    }

    window.ui = ui;
});