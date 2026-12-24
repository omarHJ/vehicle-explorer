using VehicleExplorer.Application;

namespace VehicleExplorer.Tests.Application;

public class ModelYearTests
{
    [Theory]
    [InlineData(1980, false)]
    [InlineData(1981, true)]
    [InlineData(2027, true)]
    [InlineData(2028, false)]
    public void Exists_only_from_1981_to_next_year(int value, bool expected)
    {
        var created = ModelYear.TryCreate(value, FixedClock.In2026, out var year);

        Assert.Equal(expected, created);
        Assert.Equal(expected ? value : null, year?.Value);
    }
}