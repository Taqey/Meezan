export function calculateGrahamFairValue(
  eps: number,
  bvps: number
): number | null {
  if (!Number.isFinite(eps) || !Number.isFinite(bvps) || eps <= 0 || bvps <= 0) {
    return null;
  }
  return Math.sqrt(22.5 * eps * bvps);
}
