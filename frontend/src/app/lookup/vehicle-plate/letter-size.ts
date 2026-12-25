// Everything here is a percentage of the plate's width, so it holds for a plate of any size.
const Sizes = [22, 18, 15, 12, 10, 8, 7];
const TextWidth = 86;
const TextHeight = 25;
const LetterWidth = 0.5; // Of the letter size, for capitals in Barlow Condensed.
const SmallestOneLine = 4.5;

/** The biggest letter size at which the text fits on a plate. */
export function letterSize(text: string): number {
  return Sizes.find((size) => fits(text, size)) ?? Sizes[Sizes.length - 1];
}

/** The same for text that must stay on one line. Very long text gets cut off instead of too small to read. */
export function oneLineSize(text: string): number {
  const size = TextWidth / (text.length * LetterWidth);
  return Math.min(Math.max(size, SmallestOneLine), Sizes[0]);
}

function fits(text: string, size: number): boolean {
  const lettersPerLine = Math.floor(TextWidth / (size * LetterWidth));
  return countLines(text.split(' '), lettersPerLine) * size <= TextHeight;
}

function countLines(words: string[], lettersPerLine: number): number {
  let lines = 1;
  let used = 0;

  for (const word of words) {
    if (word.length > lettersPerLine) {
      return Infinity; // A word is never broken, so no number of lines is enough.
    }

    if (used > 0 && used + 1 + word.length > lettersPerLine) {
      lines++;
      used = 0;
    }

    used += used > 0 ? 1 + word.length : word.length;
  }

  return lines;
}
