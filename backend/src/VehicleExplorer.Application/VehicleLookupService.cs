namespace VehicleExplorer.Application;

public sealed class VehicleLookupService(IVehicleCatalog catalog)
{
    public Task<IReadOnlyList<Make>> GetMakesAsync(CancellationToken cancellationToken) =>
        catalog.GetMakesAsync(cancellationToken);

    /// <summary>All models a make has for one year, each with its vehicle types.</summary>
    public async Task<IReadOnlyList<LineupModel>> GetLineupAsync(
        int makeId,
        ModelYear year,
        CancellationToken cancellationToken)
    {
        var types = await catalog.GetVehicleTypesAsync(makeId, cancellationToken);

        // NHTSA does not say which type a model has, it only lists the models of one type.
        // So we get every type at the same time and put them together.
        var modelsOfEachType = await Task.WhenAll(types.Select(async type =>
        {
            var models = await catalog.GetModelsAsync(
                makeId,
                year,
                type,
                cancellationToken
            );

            return models.Select(model => (Model: model, Type: type));
        }));

        return modelsOfEachType
            .SelectMany(pairs => pairs)
            .GroupBy(pair => pair.Model, pair => pair.Type)
            .Select(group => new LineupModel(
                group.Key.Id,
                group.Key.Name,
                group.OrderBy(type => type.Id).ToList()
            ))
            .OrderBy(model => model.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}