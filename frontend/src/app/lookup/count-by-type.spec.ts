import { countByType } from './count-by-type';

describe('countByType', () => {
  const car = { id: 2, name: 'Passenger Car' };
  const truck = { id: 3, name: 'Truck' };
  const incomplete = { id: 10, name: 'Incomplete Vehicle' };

  it('counts a model once for each of its types, in the order of the type IDs', () => {
    const counts = countByType([
      { id: 1, name: 'F-250', vehicleTypes: [incomplete, truck] },
      { id: 2, name: 'F-150', vehicleTypes: [truck] },
      { id: 3, name: 'Fusion', vehicleTypes: [car] },
    ]);

    expect(counts.map((type) => [type.name, type.count])).toEqual([
      ['Passenger Car', 1],
      ['Truck', 2],
      ['Incomplete Vehicle', 1],
    ]);
  });
});
