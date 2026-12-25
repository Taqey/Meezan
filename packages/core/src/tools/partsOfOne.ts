/** The positive values as parts of one. */
export function partsOfOne(values: [string, number][]): Map<string, number> {
  const positive = values.filter(([, v]) => v > 0);
  const total = positive.reduce((sum, [, v]) => sum + v, 0);
  return new Map(positive.map(([ticker, v]) => [ticker, v / total]));
}
