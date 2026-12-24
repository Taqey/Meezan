/** Where the slider starts and ends for a price alert: from the price now to half of it, or to twice it. Any price can be typed too. */
export function alertPriceRange(price: number, way: 'priceAbove' | 'priceBelow') {
  const step = price >= 100 ? 1 : price >= 10 ? 0.1 : 0.01;
  const snap = (v: number) => Math.max(step, roundPrice(Math.round(v / step) * step));
  return way === 'priceAbove' ? { min: snap(price), max: snap(price * 2), step, start: snap(price * 1.1) } : { min: snap(price * 0.5), max: snap(price), step, start: snap(price * 0.9) };
}

export const roundPrice = (value: number): number => Math.round(value * 100) / 100;
