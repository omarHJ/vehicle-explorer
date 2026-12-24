using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using VehicleExplorer.Api.Contracts;
using VehicleExplorer.Api.Nhtsa;

namespace VehicleExplorer.Api.Lookup;

/// <summary> Cleans up NHTSA's data (trim, sort, remove duplicates) and caches the result.</summary>
public sealed class VehicleLookupService(
    INhtsaClient nhtsa,
    IMemoryCache cache,
    IOptions<LookupOptions> options,
    ILogger<VehicleLookupService> logger)
{
    public Task<IReadOnlyList<MakeDto>> GetMakesAsync(CancellationToken cancellationToken) =>
        GetOrLoadAsync("makes", async () =>
        {
            var makes = await nhtsa.GetMakesAsync(cancellationToken);
            return CleanUp(
                makes,
                make => make.Id,
                make => make.Name,
                (id, name) => new MakeDto(id, name)
            );
        }); 

    public Task<IReadOnlyList<VehicleTypeDto>> GetVehicleTypesAsync(int makeId, CancellationToken cancellationToken) =>
        GetOrLoadAsync($"types:{makeId}", async () =>
        {
            var types = await nhtsa.GetVehicleTypesAsync(
                makeId,
                cancellationToken
            );

            return CleanUp(
                types,
                type => type.Id,
                type => type.Name,
                (id, name) => new VehicleTypeDto(id, name)
            );
        });

    public async Task<IReadOnlyList<ModelDto>> GetModelsAsync(
        int makeId,
        int year,
        int? vehicleTypeId,
        CancellationToken cancellationToken)
    {
        string? typeName = null;

        if (vehicleTypeId is not null)
        {
            var types = await GetVehicleTypesAsync(makeId, cancellationToken);

            typeName = types.FirstOrDefault(type => type.Id == vehicleTypeId)?.Name;
                        
            if (typeName is null)
            {
                return []; 
            }
        }

        var cacheKey = $"models:{makeId}:{year}:{vehicleTypeId}";

        return await GetOrLoadAsync(cacheKey, async () =>
        {
            var models = await nhtsa.GetModelsAsync(
                makeId,
                year,
                typeName,
                cancellationToken
            );

            // NHTSA uses partial name matching, keep only models that match the exact vehicle type ID.
            var matchingModels = models.Where(model =>
                vehicleTypeId is null ||
                model.VehicleTypeId == vehicleTypeId
            );

            return CleanUp(
                matchingModels,
                model => model.Id,
                model => model.Name,
                (id, name) => new ModelDto(id, name)
            );
        });
    }

    private static IReadOnlyList<TDto> CleanUp<TItem, TDto>(
        IEnumerable<TItem> items,
        Func<TItem, int> getId,
        Func<TItem, string?> getName,
        Func<int, string, TDto> create) =>
        items
            .Where(item => !string.IsNullOrWhiteSpace(getName(item)))
            .DistinctBy(getId) 
            .Select(item => (Id: getId(item), Name: getName(item)!.Trim()))
            .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .Select(item => create(item.Id, item.Name))
            .ToList();

    private async Task<IReadOnlyList<T>> GetOrLoadAsync<T>(
        string key,
        Func<Task<IReadOnlyList<T>>> load)
    {
        if (cache.TryGetValue(key, out IReadOnlyList<T>? cached)
            && cached is not null)
        {
            logger.LogDebug("Cache hit: {CacheKey}", key);
            return cached;
        }

        var loaded = await load();

        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(options.Value.CacheHours),
            Size = 1
        };

        cache.Set(key, loaded, cacheOptions);

        return loaded;
    }
}