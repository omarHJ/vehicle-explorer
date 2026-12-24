using VehicleExplorer.Api.Nhtsa;

namespace VehicleExplorer.Api.Tests;

/// <summary>Stands in for NHTSA. Tests set the data they need and can count the calls.</summary>
public sealed class FakeNhtsaClient : INhtsaClient
{
    public List<NhtsaMake> Makes { get; } = [];
    public List<NhtsaVehicleType> VehicleTypes { get; } = [];
    public List<NhtsaModel> Models { get; } = [];
    public NhtsaException? Failure { get; set; }

    public int MakesCalls { get; private set; }
    public List<string?> RequestedTypeNames { get; } = [];

    public Task<IReadOnlyList<NhtsaMake>> GetMakesAsync(CancellationToken cancellationToken)
    {
        MakesCalls++;
        return Answer(Makes);
    }

    public Task<IReadOnlyList<NhtsaVehicleType>> GetVehicleTypesAsync(int makeId, CancellationToken cancellationToken) =>
        Answer(VehicleTypes);

    public Task<IReadOnlyList<NhtsaModel>> GetModelsAsync(
        int makeId, int year, string? vehicleTypeName, CancellationToken cancellationToken)
    {
        RequestedTypeNames.Add(vehicleTypeName);
        return Answer(Models);
    }

    private Task<IReadOnlyList<T>> Answer<T>(List<T> items) =>
        Failure is null ? Task.FromResult<IReadOnlyList<T>>(items) : Task.FromException<IReadOnlyList<T>>(Failure);
}