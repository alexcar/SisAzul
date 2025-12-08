// SisAzul.Infrastructure/Extensions/ServiceCollectionExtensions.cs
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using SisAzul.Application.Interfaces.External;
using SisAzul.Application.Models.External;
using SisAzul.Infrastructure.External;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCrmIntegration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configura as opções
        //services.Configure<CrmServiceSettings>(
        //    configuration.GetSection("ExternalServices:Crm"));

        // Registra o HttpClient
        //services.AddHttpClient<ICrmServiceAdapter, CrmServiceAdapter>()
        //    .ConfigureHttpClient((serviceProvider, client) =>
        //    {
        //        var settings = serviceProvider.GetRequiredService
        //            <IOptions<CrmServiceSettings>>().Value;

        //        client.BaseAddress = new Uri(settings.BaseUrl);
        //        client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
        //        client.DefaultRequestHeaders.Add("User-Agent", "SisAzul-API/1.0");
        //    })
        //    .AddPolicyHandler(GetRetryPolicy());

        return services;
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return Policy
            .Handle<HttpRequestException>()
            .OrResult<HttpResponseMessage>(r => !r.IsSuccessStatusCode)
            .WaitAndRetryAsync(3, retryAttempt =>
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }
}