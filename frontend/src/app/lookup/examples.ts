import { ParkedVehicle } from './road/road';

/** Makes to start with, one for each kind of vehicle. The numbers are NHTSA's IDs. */
export const Examples: ParkedVehicle[] = [
  { typeId: 2, name: 'Toyota', note: 'Passenger Car', queryParams: { make: 448 } },
  { typeId: 1, name: 'Harley-Davidson', note: 'Motorcycle', queryParams: { make: 3888 } },
  { typeId: 7, name: 'Jeep', note: 'MPV', queryParams: { make: 483 } },
  { typeId: 3, name: 'Ram', note: 'Truck', queryParams: { make: 496 } },
  { typeId: 5, name: 'Blue Bird', note: 'Bus', queryParams: { make: 505 } },
  { typeId: 6, name: 'Airstream', note: 'Trailer', queryParams: { make: 10805 } },
];
