const TINY = 1e-9;

/** Moves what is above the cap to the stocks under it, then to the picks that had nothing, in the order of `tickers`: the higher in the calculation first. The cap is never under an equal split. */
export function capWeights(weights: ReadonlyMap<string, number>, tickers: string[], capPercent: number): Map<string, number> {
  const cap = Math.max(capPercent / 100, 1 / tickers.length);
  const result = new Map(weights);
  for (let round = 0; round < tickers.length * 2; round++) {
    const over = [...result].filter(([, w]) => w > cap + TINY);
    if (over.length === 0) break;
    const excess = over.reduce((sum, [, w]) => sum + w - cap, 0);
    over.forEach(([ticker]) => result.set(ticker, cap));
    spill(result, tickers, cap, excess);
  }
  return result;
}

function spill(weights: Map<string, number>, tickers: string[], cap: number, excess: number): void {
  const room = [...weights].filter(([, w]) => w < cap - TINY);
  if (room.length > 0) {
    const total = room.reduce((sum, [, w]) => sum + w, 0);
    room.forEach(([ticker, w]) => weights.set(ticker, w + (excess * w) / total));
    return;
  }
  const unused = tickers.filter((ticker) => !weights.has(ticker));
  let left = excess;
  for (const ticker of unused) {
    if (left <= TINY) return;
    weights.set(ticker, Math.min(cap, left));
    left -= Math.min(cap, left);
  }
}
