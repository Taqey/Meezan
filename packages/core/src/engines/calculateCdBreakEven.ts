export interface CdBreakEvenResult {
  keepCdFinalValueEgp: number;
  breakAndReinvestFinalValueEgp: number;
  netAdvantageEgp: number;
  shouldBreak: boolean;
}

export function calculateCdBreakEven(
  principalEgp: number,
  remainingMonths: number,
  currentCdAnnualPercent: number,
  breakPenaltyAmountEgp: number,
  newAnnualYieldPercent: number
): CdBreakEvenResult {
  const years = Math.max(0, remainingMonths) / 12;
  const keepCdFinalValueEgp =
    principalEgp * (1 + (Math.max(0, currentCdAnnualPercent) / 100) * years);

  const netAfterPenalty = Math.max(0, principalEgp - Math.max(0, breakPenaltyAmountEgp));
  const breakAndReinvestFinalValueEgp =
    netAfterPenalty * Math.pow(1 + Math.max(0, newAnnualYieldPercent) / 100, years);

  const netAdvantageEgp = breakAndReinvestFinalValueEgp - keepCdFinalValueEgp;
  return {
    keepCdFinalValueEgp,
    breakAndReinvestFinalValueEgp,
    netAdvantageEgp,
    shouldBreak: netAdvantageEgp > 0,
  };
}
