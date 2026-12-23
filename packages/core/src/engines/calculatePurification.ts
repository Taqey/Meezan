export type PurificationApproach = 'musaffa' | 'sp' | 'aaoifi' | 'faisal';

export interface PurificationInput {
  approach: PurificationApproach;
  purificationRatioPercent: number;
  dividendsEgp: number;
  realizedCapitalGainEgp: number;
  sharesCount: number;
  prohibitedIncomePerShareEgp: number;
  holdingDays: number;
}

export interface PurificationResult {
  purificationAmountEgp: number;
  netHalalGainEgp: number;
}

export function calculatePurification(input: PurificationInput): PurificationResult {
  const ratio = Math.max(0, input.purificationRatioPercent) / 100;
  const dividends = Math.max(0, input.dividendsEgp);
  const capGain = Math.max(0, input.realizedCapitalGainEgp);

  let purificationAmountEgp = 0;
  if (input.approach === 'musaffa') {
    purificationAmountEgp = ratio * dividends;
  } else if (input.approach === 'sp' || input.approach === 'faisal') {
    purificationAmountEgp = ratio * (dividends + capGain);
  } else {
    const shares = Math.max(0, input.sharesCount);
    const perShare = Math.max(0, input.prohibitedIncomePerShareEgp);
    const days = Math.min(365, Math.max(0, input.holdingDays));
    purificationAmountEgp = shares * perShare * (days / 365);
  }

  const totalGain = dividends + capGain;
  return {
    purificationAmountEgp,
    netHalalGainEgp: Math.max(0, totalGain - purificationAmountEgp),
  };
}
