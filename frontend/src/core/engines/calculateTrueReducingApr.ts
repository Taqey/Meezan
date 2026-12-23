export interface TrueAprResult {
  trueAprPercent: number;
  monthlyInstallment: number;
  totalHiddenCost: number;
}

export function calculateTrueReducingApr(
  principal: number,
  months: number,
  flatRatePercent: number,
  adminFeePercent = 0
): TrueAprResult {
  if (principal <= 0 || months <= 0) {
    return { trueAprPercent: 0, monthlyInstallment: 0, totalHiddenCost: 0 };
  }
  const flatRate = Math.max(0, flatRatePercent) / 100;
  const adminFee = principal * (Math.max(0, adminFeePercent) / 100);
  const totalInterest = principal * flatRate * (months / 12);
  const monthlyInstallment = (principal + totalInterest) / months;
  const netProceeds = Math.max(1, principal - adminFee);

  let low = 0.0001;
  let high = 0.5;
  for (let i = 0; i < 48; i++) {
    const mid = (low + high) / 2;
    const pv = (monthlyInstallment * (1 - Math.pow(1 + mid, -months))) / mid;
    if (pv > netProceeds) low = mid;
    else high = mid;
  }

  return {
    trueAprPercent: ((low + high) / 2) * 12 * 100,
    monthlyInstallment,
    totalHiddenCost: totalInterest + adminFee,
  };
}
