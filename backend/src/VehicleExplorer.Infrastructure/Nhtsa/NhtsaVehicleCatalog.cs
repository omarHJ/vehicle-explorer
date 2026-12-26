using System.Net.Http.Json;
using System.Text.Json;
using Polly.CircuitBreaker;
using Polly.RateLimiting;
using Polly.Timeout;
using VehicleExplorer.Application;

namespace VehicleExplorer.Infrastructure.Nhtsa;

/// <summary>Adapter: calls NHTSA and turns its answers into clean lists of our own types.</summary>
public sealed class NhtsaVehicleCatalog(HttpClient http) : IVehicleCatalog
{
    public async Task<IReadOnlyList<Make>> GetMakesAsync(CancellationToken cancellationToken)
    {
        var makes = await GetAsync<NhtsaMake>("getallmakes", cancellationToken);

        return CleanUp(
            makes,
            make => make.Id,
            make => make.Name,
            (id, name) => new Make(id, name)
        );
    }

    public async Task<IReadOnlyList<VehicleType>> GetVehicleTypesAsync(int makeId, CancellationToken cancellationToken)
    {
        var types = await GetAsync<NhtsaVehicleType>($"GetVehicleTypesForMakeId/{makeId}", cancellationToken);

        return CleanUp(
            types,
            type => type.Id,
            type => type.Name,
            (id, name) => new VehicleType(id, name)
        );
    }

    public async Task<IReadOnlyList<VehicleModel>> GetModelsAsync(
        int makeId,
        ModelYear year,
        VehicleType type,
        CancellationToken cancellationToken)
    {
        var typeName = Uri.EscapeDataString(type.Name); // NHTSA filters by type name, not by ID.

        var models = await GetAsync<NhtsaModel>(
            $"GetModelsForMakeIdYear/makeId/{makeId}/modelyear/{year.Value}/vehicletype/{typeName}",
            cancellationToken
        );

        // NHTSA uses partial name matching, keep only models that match the exact vehicle type ID.
        return CleanUp(
            models.Where(model => model.VehicleTypeId == type.Id),
            model => model.Id,
            model => model.Name,
            (id, name) => new VehicleModel(id, name)
        );
    }

    private async Task<IReadOnlyList<T>> GetAsync<T>(string path, CancellationToken cancellationToken)
    {
        try
        {
            var response = await http.GetFromJsonAsync<NhtsaResponse<T>>($"{path}?format=json", cancellationToken);

            return response?.Results
                ?? throw new CatalogUnavailableException($"NHTSA sent no results field for '{path}'.", isTimeout: false);
        }
        catch (Exception ex) when (IsTimeout(ex, cancellationToken))
        {
            throw new CatalogUnavailableException($"NHTSA took too long to answer '{path}'.", isTimeout: true, ex);
        }
        // JsonException also covers the HTML error pages NHTSA sometimes sends with status 200.
        catch (Exception ex) when (ex is HttpRequestException or JsonException or BrokenCircuitException or RateLimiterRejectedException)
        {
            throw new CatalogUnavailableException($"NHTSA request '{path}' failed.", isTimeout: false, ex);
        }
    }

    // A cancellation we did not ask for is a timeout. One we did ask for (the user moved on) is not an error.
    private static bool IsTimeout(Exception ex, CancellationToken cancellationToken) =>
        ex is TimeoutRejectedException
        || (ex is OperationCanceledException && !cancellationToken.IsCancellationRequested);

    private static IReadOnlyList<TResult> CleanUp<TItem, TResult>(
        IEnumerable<TItem> items,
        Func<TItem, int> getId,
        Func<TItem, string?> getName,
        Func<int, string, TResult> create) =>
        items
            .Where(item => !string.IsNullOrWhiteSpace(getName(item)))
            .Select(item => (Id: getId(item), Name: getName(item)!.Trim()))
            .OrderBy(item => item.Name, StringComparer.OrdinalIgnoreCase)
            .Select(item => create(item.Id, item.Name))
            .ToList();
}