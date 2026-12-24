using System.Text.Json.Serialization;

namespace VehicleExplorer.Infrastructure.Nhtsa;

// The JSON shapes NHTSA sends. Its field names are inconsistent (Make_ID, VehicleTypeId),
// so each one is mapped by hand. These types never leave this folder.

internal sealed record NhtsaResponse<T>(IReadOnlyList<T>? Results);

internal sealed record NhtsaMake(
    [property: JsonPropertyName("Make_ID")] int Id,
    [property: JsonPropertyName("Make_Name")] string? Name);

internal sealed record NhtsaVehicleType(
    [property: JsonPropertyName("VehicleTypeId")] int Id,
    [property: JsonPropertyName("VehicleTypeName")] string? Name);

internal sealed record NhtsaModel(
    [property: JsonPropertyName("Model_ID")] int Id,
    [property: JsonPropertyName("Model_Name")] string? Name,
    [property: JsonPropertyName("VehicleTypeId")] int VehicleTypeId);