using System.ComponentModel.DataAnnotations;

namespace VehicleExplorer.Infrastructure.Caching;

public sealed class CacheOptions
{
    public const string SectionName = "Cache";

    [Range(1, 168)]
    public int Hours { get; init; } = 24;
}