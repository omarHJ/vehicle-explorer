import { Make } from '../vehicle-api';
import { WellKnownMakes } from './well-known-makes';

export function findMakes(makes: Make[], text: string): Make[] {
  const wanted = simplify(text);

  if (wanted === '') {
    return makes.filter((make) => WellKnownMakes.has(make.name));
  }

  const wellKnown: Make[] = [];
  const startsWith: Make[] = [];
  const contains: Make[] = [];

  for (const make of makes) {
    const name = simplify(make.name);

    if (name.startsWith(wanted)) {
      (WellKnownMakes.has(make.name) ? wellKnown : startsWith).push(make);
    } else if (name.includes(wanted)) {
      contains.push(make);
    }
  }

  return [...wellKnown, ...startsWith, ...contains];
}

function simplify(text: string): string {
  return text
    .toLowerCase()
    .replace(/[^a-z0-9]+/g, ' ')
    .trim();
}
