import { findMakes } from './find-makes';

describe('findMakes', () => {
  const makes = [
    { id: 11, name: '#1 ALPINE CUSTOMS' },
    { id: 1, name: 'AMERICAN HONDA' },
    { id: 474, name: 'HONDA' },
    { id: 449, name: 'MERCEDES-BENZ' },
  ];

  it('puts names that start with the text first', () => {
    expect(findMakes(makes, 'hon').map((make) => make.id)).toEqual([474, 1]);
  });

  it('puts well-known makes before others that start with the text', () => {
    const toy = [
      { id: 1, name: 'TOY CARRIERS, INC' },
      { id: 448, name: 'TOYOTA' },
    ];

    expect(findMakes(toy, 'toy').map((make) => make.id)).toEqual([448, 1]);
  });

  it('ignores case and punctuation', () => {
    expect(findMakes(makes, 'mercedes benz').map((make) => make.id)).toEqual([449]);
  });

  it('offers well-known makes before anything is typed', () => {
    expect(findMakes(makes, '').map((make) => make.id)).toEqual([474, 449]);
  });
});
