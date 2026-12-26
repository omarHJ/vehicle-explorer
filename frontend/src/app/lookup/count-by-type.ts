import { VehicleModel, VehicleType } from './vehicle-api';

export interface TypeCount extends VehicleType {
  count: number;
}

/**
 * The vehicle types these models have, with the number of models of each.
 * Always in the order of NHTSA's IDs, so a type keeps its place when the year changes.
 */
export function countByType(models: VehicleModel[]): TypeCount[] {
  const counts = new Map<number, TypeCount>();

  for (const type of models.flatMap((model) => model.vehicleTypes)) {
    const count = counts.get(type.id)?.count ?? 0;
    counts.set(type.id, { ...type, count: count + 1 });
  }

  return [...counts.values()].sort((a, b) => a.id - b.id);
}
