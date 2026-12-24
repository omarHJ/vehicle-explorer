namespace VehicleExplorer.Api.Tests;

/// <summary>Pins today's date, so year tests do not break next January.</summary>
public sealed class FixedClock(int year) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => new(year, 6, 1, 0, 0, 0, TimeSpan.Zero);
}