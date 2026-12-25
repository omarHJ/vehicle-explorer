import { letterSize, oneLineSize } from './letter-size';

describe('letterSize', () => {
  it('gives short names the biggest letters', () => {
    expect(letterSize('ACCORD')).toBe(22);
  });

  it('uses smaller letters so a longer name stays on one line', () => {
    expect(letterSize('CBR1000RR')).toBe(18);
  });

  it('counts on a second line for names of several words', () => {
    // 18 letters on one line would need size 9.
    expect(letterSize('COMMERCIAL CHASSIS')).toBe(12);
  });

  it('never needs a line that is wider than the plate for a single long word', () => {
    expect(letterSize('HARLEY-DAVIDSON')).toBe(10);
  });
});

describe('oneLineSize', () => {
  it('shrinks the letters while a long name is typed', () => {
    expect(oneLineSize('BMW')).toBe(22);
    expect(oneLineSize('ATLANTIC MARINE TRAILERS')).toBeCloseTo(7.2, 1);
  });

  it('stays readable for the longest names', () => {
    expect(oneLineSize('X'.repeat(72))).toBe(4.5);
  });
});
