using System.Text.Json;

using Polly.CircuitBreaker;
using Polly.Timeout;

namespace VehicleExplorer.Api.Nhtsa;

public sealed class NhtsaClient(HttpClient http) : INhtsaClient
{
    public Task<IReadOnlyList<NhtsaMake>> GetMakesAsync(CancellationToken cancellationToken) =>
        GetAsync<NhtsaMake>("getallmakes", cancellationToken);

    public Task<IReadOnlyList<NhtsaVehicleType>> GetVehicleTypesAsync(int makeId, CancellationToken cancellationToken) =>
        GetAsync<NhtsaVehicleType>($"GetVehicleTypesForMakeId/{makeId}", cancellationToken);

    public Task<IReadOnlyList<NhtsaModel>> GetModelsAsync(int makeId, int year, string? vehicleTypeName, CancellationToken cancellationToken)
    {
        var path = $"GetModelsForMakeIdYear/makeId/{makeId}/modelyear/{year}";
        if (vehicleTypeName is not null)
        {
            path += $"/vehicletype/{Uri.EscapeDataString(vehicleTypeName)}";
        }

        return GetAsync<NhtsaModel>(path, cancellationToken);
    }

    private async Task<IReadOnlyList<T>> GetAsync<T>(string path, CancellationToken cancellationToken)
    {
        try
        {
            var response = await http.GetFromJsonAsync<NhtsaResponse<T>>($"{path}?format=json", cancellationToken);

            return response?.Results
                ?? throw new NhtsaException($"NHTSA sent no results field for '{path}'.", isTimeout: false);
        }
        catch (Exception ex) when (IsTimeout(ex, cancellationToken))
        {
            throw new NhtsaException($"NHTSA took too long to answer '{path}'.", isTimeout: true, ex);
        }
        // JsonException also covers the HTML error pages NHTSA sometimes sends with status 200.
        catch (Exception ex) when (ex is HttpRequestException or JsonException or BrokenCircuitException)
        {
            throw new NhtsaException($"NHTSA request '{path}' failed.", isTimeout: false, ex);
        }
    }

    // A cancellation we did not ask for is a timeout. One we did ask for (the user moved on) is not an error.
    private static bool IsTimeout(Exception ex, CancellationToken cancellationToken) =>
        ex is TimeoutRejectedException
        || (ex is OperationCanceledException && !cancellationToken.IsCancellationRequested);
}