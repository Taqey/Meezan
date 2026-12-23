export function calculateFisherRealReturn(
  nominalRate: number,
  inflationRate: number
): number {
  if (inflationRate <= -1) return 0;
  return (1 + nominalRate) / (1 + inflationRate) - 1;
}
