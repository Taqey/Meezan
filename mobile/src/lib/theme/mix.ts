/** Solid mix of two hex colours; `amount` is the share of the first one. */
export function mix(a: string, b: string, amount: number): string {
  const part = (hex: string, i: number) => parseInt(hex.slice(1 + i * 2, 3 + i * 2), 16);
  return '#' + [0, 1, 2].map((i) => Math.round(part(a, i) * amount + part(b, i) * (1 - amount)).toString(16).padStart(2, '0')).join('');
}
