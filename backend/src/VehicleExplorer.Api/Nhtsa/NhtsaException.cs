namespace VehicleExplorer.Api.Nhtsa;

/// <summary>NHTSA could not be reached, was too slow, or sent something we cannot read.</summary>
public sealed class NhtsaException(string message, bool isTimeout, Exception? innerException = null)
    : Exception(message, innerException)
{
    public bool IsTimeout { get; } = isTimeout;
}