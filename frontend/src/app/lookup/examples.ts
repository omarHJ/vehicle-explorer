import { VehicleType } from './vehicle-api';

/** Makes to start with, one for each kind of vehicle, so the plate colours are seen before the first search. */
export const Examples: { id: number; name: string; type: VehicleType }[] = [
  { id: 448, name: 'Toyota', type: { id: 2, name: 'Passenger Car' } },
  { id: 3888, name: 'Harley-Davidson', type: { id: 1, name: 'Motorcycle' } },
  { id: 483, name: 'Jeep', type: { id: 7, name: 'Multipurpose Passenger Vehicle (MPV)' } },
  { id: 450, name: 'Freightliner', type: { id: 3, name: 'Truck' } },
  { id: 505, name: 'Blue Bird', type: { id: 5, name: 'Bus' } },
  { id: 10805, name: 'Airstream', type: { id: 6, name: 'Trailer' } },
];
