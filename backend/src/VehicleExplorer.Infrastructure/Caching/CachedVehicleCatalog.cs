using System.ComponentModel;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VehicleExplorer.Application;

namespace VehicleExplorer.Infrastructure.Caching;

/// <summary>Decorator: answers from memory when it can, and asks the real catalog when it cannot.</summary>
public sealed class CachedVehicleCatalog(
    IVehicleCatalog inner,
    HybridCache cache,
    IOptions<CacheOptions> options,
    ILogger<CachedVehicleCatalog> logger) : IVehicleCatalog
{
    public Task<IReadOnlyList<Make>> GetMakesAsync(CancellationToken cancellationToken) =>
        GetOrLoadAsync(
            "makes",
            inner.GetMakesAsync,
            cancellationToken
        );

    public Task<IReadOnlyList<VehicleType>> GetVehicleTypesAsync(int makeId, CancellationToken cancellationToken) =>
        GetOrLoadAsync(
            $"types:{makeId}",
            token => inner.GetVehicleTypesAsync(makeId, token),
            cancellationToken
        );

    public Task<IReadOnlyList<VehicleModel>> GetModelsAsync(
        int makeId,
        ModelYear year,
        VehicleType type,
        CancellationToken cancellationToken) =>
        GetOrLoadAsync(
            $"models:{makeId}:{year.Value}:{type.Id}",
            token => inner.GetModelsAsync(makeId, year, type, token),
            cancellationToken
        );

    private async Task<IReadOnlyList<T>> GetOrLoadAsync<T>(
        string key,
        Func<CancellationToken, Task<IReadOnlyList<T>>> load,
        CancellationToken cancellationToken)
    {
        var cacheOptions = new HybridCacheEntryOptions
        {
            Expiration = TimeSpan.FromHours(options.Value.Hours)
        };

        // using HybridCache, If many users need the same list at the same time, it is loaded once and they all wait for it.
        // If loading fails, nothing is stored, so failures are never cached.
        var entry = await cache.GetOrCreateAsync(
            key,
            async token =>
            {
                logger.LogDebug("Cache miss: {CacheKey}", key);
                return new CachedList<T>(await load(token));
            },
            cacheOptions,
            cancellationToken: cancellationToken
        );

        return entry.Items;
    }

    // HybridCache copies an entry on every read, unless its type is marked as immutable.
    [ImmutableObject(true)]
    private sealed record CachedList<T>(IReadOnlyList<T> Items);
}