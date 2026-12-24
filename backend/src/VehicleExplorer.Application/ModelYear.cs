using System.Diagnostics.CodeAnalysis;

namespace VehicleExplorer.Application;

/// <summary>A model year we can look up. TryCreate is the only way to get one, so an invalid year cannot exist.</summary>
public sealed record ModelYear
{
    public const int First = 1981; // NHTSA has no models before 1981

    private ModelYear(int value) => Value = value;

    public int Value { get; }

    public static int Latest(TimeProvider clock) => clock.GetUtcNow().Year + 1; // Next year's models are already on sale this year.

    public static bool TryCreate(
        int value,
        TimeProvider clock,
        [NotNullWhen(true)] out ModelYear? year)
    {
        year = value >= First && value <= Latest(clock)
            ? new ModelYear(value)
            : null;

        return year is not null;
    }
}