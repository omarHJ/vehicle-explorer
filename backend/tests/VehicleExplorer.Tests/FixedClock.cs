using VehicleExplorer.Application;

namespace VehicleExplorer.Tests;

/// <summary>Pins today's date, so year tests do not break next January.</summary>
public sealed class FixedClock(int currentYear) : TimeProvider
{
    public static readonly FixedClock In2026 = new(2026);

    public static ModelYear CreateYear(int year) =>
        ModelYear.TryCreate(year, In2026, out var modelYear)
            ? modelYear
            : throw new ArgumentOutOfRangeException(nameof(year));

    public override DateTimeOffset GetUtcNow() => new(currentYear, 6, 1, 0, 0, 0, TimeSpan.Zero);
}