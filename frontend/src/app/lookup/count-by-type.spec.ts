import { countByType } from './count-by-type';

describe('countByType', () => {
  const car = { id: 2, name: 'Passenger Car' };
  const truck = { id: 3, name: 'Truck' };
  const incomplete = { id: 10, name: 'Incomplete Vehicle' };

  it('counts a model once for each of its types and puts the biggest type first', () => {
    const counts = countByType([
      { id: 1, name: 'Fusion', vehicleTypes: [car] },
      { id: 2, name: 'F-150', vehicleTypes: [truck] },
      { id: 3, name: 'F-250', vehicleTypes: [truck, incomplete] },
    ]);

    expect(counts.map((type) => [type.name, type.count])).toEqual([
      ['Truck', 2],
      ['Passenger Car', 1],
      ['Incomplete Vehicle', 1],
    ]);
  });
});
