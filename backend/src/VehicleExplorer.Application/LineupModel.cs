namespace VehicleExplorer.Application;

/// <summary>One model in a make's line-up for a year, with every vehicle type NHTSA lists it under.</summary>
public sealed record LineupModel(int Id, string Name, IReadOnlyList<VehicleType> VehicleTypes);