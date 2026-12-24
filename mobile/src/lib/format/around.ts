const HALF_UP = [0.5, 0.75, 1, 1.5] as const;

/** Ready amounts near a number the question is about, in round figures. Undefined when there is nothing to go by. */
export function around(base: number, parts: readonly number[] = HALF_UP): number[] | undefined {
  const list = [...new Set(parts.map((part) => round(base * part)))].filter((x) => x >= 10).sort((a, b) => a - b);
  return list.length > 1 ? list : undefined;
}

/** Two figures that count: 7,650 becomes 7,700 and 384,000 becomes 380,000. */
function round(value: number): number {
  if (!(value > 0)) return 0;
  const step = 10 ** Math.max(0, Math.floor(Math.log10(value)) - 1);
  return Math.round(value / step) * step;
}
