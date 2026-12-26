using System.Threading.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using VehicleExplorer.Application;
using VehicleExplorer.Infrastructure.Caching;
using VehicleExplorer.Infrastructure.Nhtsa;

namespace VehicleExplorer.Infrastructure;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddOptions<NhtsaOptions>()
            .BindConfiguration(NhtsaOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CacheOptions>()
            .BindConfiguration(CacheOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddMemoryCache(options => options.SizeLimit = 50 * 1024 * 1024); // 50 MB
        services.AddHybridCache(); // Keeps its entries in the memory cache above.

        // NHTSA blocks an address for a while after about 150 calls in 20 seconds.
        var nhtsaLimiter = new TokenBucketRateLimiter(new TokenBucketRateLimiterOptions
        {
            TokenLimit = 20,
            TokensPerPeriod = 2,
            ReplenishmentPeriod = TimeSpan.FromSeconds(1),
            QueueLimit = 20 // The last one waits 10 s.
        });

        services.AddHttpClient<NhtsaVehicleCatalog>((provider, http) =>
        {
            http.BaseAddress = new Uri(provider.GetRequiredService<IOptions<NhtsaOptions>>().Value.BaseUrl);
            http.DefaultRequestHeaders.UserAgent.ParseAdd("VehicleExplorer/1.0");
        })
            .AddStandardResilienceHandler(options =>
            {
                // If NHTSA is slow or failing, try once more. Showing models takes two rounds of calls
                // (the types, then the models of each type). A round may wait 10 s for the limiter and then
                // take 14 s, so 48 s for both. nginx and CloudFront stop waiting after 60 s: we give up first
                // and return our own error message.
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(6);
                options.Retry.MaxRetryAttempts = 1;
                options.Retry.Delay = TimeSpan.FromSeconds(1);
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(14);
                options.RateLimiter.RateLimiter = arguments =>
                    nhtsaLimiter.AcquireAsync(1, arguments.Context.CancellationToken);
            });

        services.AddTransient<IVehicleCatalog>(provider =>
            ActivatorUtilities.CreateInstance<CachedVehicleCatalog>(
                provider,
                provider.GetRequiredService<NhtsaVehicleCatalog>()
            )
        );

        return services;
    }
}