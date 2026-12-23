/** Long numbers get smaller so they never leave the screen. */
export function figureSize(text: string, max: number): number {
  const length = text.length;
  return Math.round(max * (length <= 5 ? 1 : length === 6 ? 0.9 : length === 7 ? 0.77 : length === 8 ? 0.68 : length <= 10 ? 0.55 : 0.46));
}
