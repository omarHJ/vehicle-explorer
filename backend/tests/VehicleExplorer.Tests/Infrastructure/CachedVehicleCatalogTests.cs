using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VehicleExplorer.Application;
using VehicleExplorer.Infrastructure.Caching;

namespace VehicleExplorer.Tests.Infrastructure;

public class CachedVehicleCatalogTests
{
    private readonly FakeVehicleCatalog _inner = new();
    private readonly CachedVehicleCatalog _catalog;

    public CachedVehicleCatalogTests()
    {
        var services = new ServiceCollection();
        services.AddHybridCache();

        _catalog = new CachedVehicleCatalog(
            _inner,
            services.BuildServiceProvider().GetRequiredService<HybridCache>(),
            Options.Create(new CacheOptions()),
            NullLogger<CachedVehicleCatalog>.Instance);
    }

    [Fact]
    public async Task Asks_the_real_catalog_only_once_for_the_same_data()
    {
        await _catalog.GetMakesAsync(CancellationToken.None);
        await _catalog.GetMakesAsync(CancellationToken.None);

        Assert.Equal(1, _inner.MakesCalls);
    }

    [Fact]
    public async Task Shares_one_call_between_requests_that_arrive_together()
    {
        var gate = new TaskCompletionSource();
        _inner.Gate = gate.Task;

        var requests = Enumerable.Range(0, 10)
            .Select(_ => _catalog.GetMakesAsync(CancellationToken.None))
            .ToList();
        gate.SetResult();
        await Task.WhenAll(requests);

        Assert.Equal(1, _inner.MakesCalls);
    }

    [Fact]
    public async Task Does_not_cache_a_failure()
    {
        _inner.Failure = new CatalogUnavailableException("down", isTimeout: false);
        await Assert.ThrowsAsync<CatalogUnavailableException>(() => _catalog.GetMakesAsync(CancellationToken.None));

        _inner.Failure = null;
        _inner.Makes.Add(new(1, "BMW"));

        Assert.Single(await _catalog.GetMakesAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Keeps_years_and_types_apart()
    {
        var car = new VehicleType(2, "Passenger Car");
        var truck = new VehicleType(3, "Truck");

        await _catalog.GetModelsAsync(474, FixedClock.CreateYear(2015), car, CancellationToken.None);
        await _catalog.GetModelsAsync(474, FixedClock.CreateYear(2015), truck, CancellationToken.None);
        await _catalog.GetModelsAsync(474, FixedClock.CreateYear(2016), truck, CancellationToken.None);

        Assert.Equal([car, truck, truck], _inner.RequestedTypes);
    }
}