using Microsoft.Extensions.Options;

namespace VehicleExplorer.Api.Lookup;

public sealed class ModelYearRange(IOptions<LookupOptions> options, TimeProvider clock)
{
    public int Min => options.Value.MinModelYear;

    public int Max => clock.GetUtcNow().Year + 1; // Next year's models are already on sale this year.

    public bool Contains(int year) => year >= Min && year <= Max;
}