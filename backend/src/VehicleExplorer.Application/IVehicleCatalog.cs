namespace VehicleExplorer.Application;

/// <summary>Where vehicle data comes from. Lists are sorted by name, and a failure throws CatalogUnavailableException.</summary>
public interface IVehicleCatalog
{
    Task<IReadOnlyList<Make>> GetMakesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<VehicleType>> GetVehicleTypesAsync(int makeId, CancellationToken cancellationToken);

    Task<IReadOnlyList<VehicleModel>> GetModelsAsync(
        int makeId,
        ModelYear year,
        VehicleType type,
        CancellationToken cancellationToken);
}