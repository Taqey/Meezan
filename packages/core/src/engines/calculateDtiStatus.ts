export type DtiStatus = 'safe' | 'caution' | 'high';

export function calculateDtiStatus(
  monthlyInstallments: number,
  monthlyNetIncome: number
): { ratioPercent: number; status: DtiStatus } {
  if (monthlyNetIncome <= 0) {
    return { ratioPercent: 100, status: 'high' };
  }
  const ratioPercent = (Math.max(0, monthlyInstallments) / monthlyNetIncome) * 100;
  if (ratioPercent <= 36) return { ratioPercent, status: 'safe' };
  if (ratioPercent <= 43) return { ratioPercent, status: 'caution' };
  return { ratioPercent, status: 'high' };
}
