using VehicleExplorer.Application;

namespace VehicleExplorer.Tests;

/// <summary>Stands in for the data source. Tests set the data they need and can count the calls.</summary>
public sealed class FakeVehicleCatalog : IVehicleCatalog
{
    public List<Make> Makes { get; } = [];
    public Dictionary<VehicleType, VehicleModel[]> ModelsByType { get; } = [];
    public CatalogUnavailableException? Failure { get; set; }

    /// <summary>GetMakesAsync waits for this, so a test can keep a call running.</summary>
    public Task Gate { get; set; } = Task.CompletedTask;

    public int MakesCalls { get; private set; }
    public List<VehicleType> RequestedTypes { get; } = [];

    public async Task<IReadOnlyList<Make>> GetMakesAsync(CancellationToken cancellationToken)
    {
        MakesCalls++;
        await Gate;
        return await Answer(Makes);
    }

    public Task<IReadOnlyList<VehicleType>> GetVehicleTypesAsync(int makeId, CancellationToken cancellationToken) =>
        Answer(ModelsByType.Keys);

    public Task<IReadOnlyList<VehicleModel>> GetModelsAsync(
        int makeId,
        ModelYear year,
        VehicleType type,
        CancellationToken cancellationToken)
    {
        RequestedTypes.Add(type);
        return Answer(ModelsByType.GetValueOrDefault(type, []));
    }

    private Task<IReadOnlyList<T>> Answer<T>(IEnumerable<T> items) =>
        Failure is null
            ? Task.FromResult<IReadOnlyList<T>>([.. items])
            : Task.FromException<IReadOnlyList<T>>(Failure);
}