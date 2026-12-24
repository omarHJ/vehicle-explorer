using Microsoft.Extensions.Options;

namespace VehicleExplorer.Api.Nhtsa;

public static class NhtsaRegistration
{
    public static IServiceCollection AddNhtsaClient(this IServiceCollection services)
    {
        services.AddOptions<NhtsaOptions>()
            .BindConfiguration(NhtsaOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<INhtsaClient, NhtsaClient>((provider, http) =>
            {
                http.BaseAddress = new Uri(provider.GetRequiredService<IOptions<NhtsaOptions>>().Value.BaseUrl);
                http.DefaultRequestHeaders.UserAgent.ParseAdd("VehicleExplorer/1.0");
            })
            .AddStandardResilienceHandler(options =>
            {
                // 3 tries of up to 6 s, plus the waits between them, fit inside 25 s.
                // The total stays under 30 s, when CloudFront gives up on the server by default.
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(6);
                options.Retry.MaxRetryAttempts = 2;
                options.Retry.Delay = TimeSpan.FromSeconds(1);
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(25);
            });

        return services;
    }
}