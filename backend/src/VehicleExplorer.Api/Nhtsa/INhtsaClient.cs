namespace VehicleExplorer.Api.Nhtsa;


public interface INhtsaClient
{
    Task<IReadOnlyList<NhtsaMake>> GetMakesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<NhtsaVehicleType>> GetVehicleTypesAsync(int makeId, CancellationToken cancellationToken);

    Task<IReadOnlyList<NhtsaModel>> GetModelsAsync(int makeId, int year, string? vehicleTypeName, CancellationToken cancellationToken);
}