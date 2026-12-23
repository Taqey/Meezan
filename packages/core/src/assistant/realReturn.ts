/** Fisher: what is left of a yearly return after inflation. All in percent. */
export function realReturn(nominal: number, inflation: number): number {
  return ((1 + nominal / 100) / (1 + inflation / 100) - 1) * 100;
}
