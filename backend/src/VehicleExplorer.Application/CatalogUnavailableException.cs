namespace VehicleExplorer.Application;

/// <summary>The vehicle data source could not be reached, was too slow, or sent something we cannot read.</summary>
public sealed class CatalogUnavailableException(string message, bool isTimeout, Exception? innerException = null)
    : Exception(message, innerException)
{
    public bool IsTimeout { get; } = isTimeout;
}