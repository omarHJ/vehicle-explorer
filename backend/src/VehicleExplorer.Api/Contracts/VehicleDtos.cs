namespace VehicleExplorer.Api.Contracts;

public sealed record MakeDto(int Id, string Name);

public sealed record VehicleTypeDto(int Id, string Name);

public sealed record ModelDto(int Id, string Name, IEnumerable<VehicleTypeDto> VehicleTypes);