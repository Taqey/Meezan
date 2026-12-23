/** A ring slice between two shares of the circle (0 to 1), clockwise from the top. */
export function arcPath(from: number, to: number, center = 114, outer = 110, inner = 68): string {
  if (to - from < 0.0008) return '';
  if (to - from > 0.9995) {
    const middle = (from + to) / 2;
    return arcPath(from, middle - 0.00001, center, outer, inner) + arcPath(middle, to - 0.0003, center, outer, inner);
  }
  const point = (share: number, radius: number) => {
    const angle = (share - 0.25) * Math.PI * 2;
    return `${(center + radius * Math.cos(angle)).toFixed(2)} ${(center + radius * Math.sin(angle)).toFixed(2)}`;
  };
  const large = to - from > 0.5 ? 1 : 0;
  return `M${point(from, outer)}A${outer} ${outer} 0 ${large} 1 ${point(to, outer)}L${point(to, inner)}A${inner} ${inner} 0 ${large} 0 ${point(from, inner)}Z`;
}
