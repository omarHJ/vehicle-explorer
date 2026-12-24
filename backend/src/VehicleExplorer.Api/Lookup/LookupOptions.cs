using System.ComponentModel.DataAnnotations;

namespace VehicleExplorer.Api.Lookup;

public sealed class LookupOptions
{
    public const string SectionName = "Lookup";

    [Range(1900, 2100)]
    public int MinModelYear { get; init; } = 1981; // NHTSA has no models before 1981

    [Range(1, 168)]
    public int CacheHours { get; init; } = 24;
}