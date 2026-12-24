using System.Text.Json.Serialization;

namespace VehicleExplorer.Api.Nhtsa;

// The JSON shapes NHTSA sends. Its field names are inconsistent (Make_ID, VehicleTypeId),
// so each one is mapped by hand. These types never leave the backend.

public sealed record NhtsaResponse<T>(IReadOnlyList<T>? Results);

public sealed record NhtsaMake(
    [property: JsonPropertyName("Make_ID")] int Id,
    [property: JsonPropertyName("Make_Name")] string? Name);

public sealed record NhtsaVehicleType(
    [property: JsonPropertyName("VehicleTypeId")] int Id,
    [property: JsonPropertyName("VehicleTypeName")] string? Name);

// VehicleTypeId is only filled in when the request filters by vehicle type.
public sealed record NhtsaModel(
    [property: JsonPropertyName("Model_ID")] int Id,
    [property: JsonPropertyName("Model_Name")] string? Name,
    [property: JsonPropertyName("VehicleTypeId")] int? VehicleTypeId = null);