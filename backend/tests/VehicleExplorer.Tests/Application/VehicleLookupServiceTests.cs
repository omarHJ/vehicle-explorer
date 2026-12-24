using VehicleExplorer.Application;

namespace VehicleExplorer.Tests.Application;

public class VehicleLookupServiceTests
{
    private static readonly VehicleType Car = new(2, "Passenger Car");
    private static readonly VehicleType Truck = new(3, "Truck");
    private static readonly VehicleType Incomplete = new(10, "Incomplete Vehicle");

    private readonly FakeVehicleCatalog _catalog = new();

    [Fact]
    public async Task Gives_every_model_its_vehicle_type()
    {
        _catalog.ModelsByType[Truck] = [new(1866, "Ridgeline")];
        _catalog.ModelsByType[Car] = [new(1861, "Accord"), new(1863, "Civic")];

        Assert.Equal(
            ["Accord: Passenger Car", "Civic: Passenger Car", "Ridgeline: Truck"],
            await GetLineupAsync()
        );
    }

    [Fact]
    public async Task Lists_a_model_once_with_all_its_types()
    {
        _catalog.ModelsByType[Incomplete] = [new(1801, "F-250")];
        _catalog.ModelsByType[Truck] = [new(1781, "F-150"), new(1801, "F-250")];

        Assert.Equal(
            ["F-150: Truck", "F-250: Truck, Incomplete Vehicle"],
            await GetLineupAsync()
        );
    }

    [Fact]
    public async Task Is_empty_for_a_make_without_vehicle_types()
    {
        Assert.Empty(await GetLineupAsync());
    }

    private async Task<IEnumerable<string>> GetLineupAsync()
    {
        var models = await new VehicleLookupService(_catalog).GetLineupAsync(
            474,
            FixedClock.CreateYear(2015),
            CancellationToken.None
        );

        return models.Select(model =>
            $"{model.Name}: {string.Join(", ", model.VehicleTypes.Select(type => type.Name))}");
    }
}