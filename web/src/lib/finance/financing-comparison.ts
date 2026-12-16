export function computeFinancingComparison(params: {
  cashPrice: number;
  downPayment: number;
  monthlyInstallment: number;
  months: number;
  altAnnualReturnPct: number;
  userIncome: number;
  userExistingInstallments: number;
}) {
  const totalPaid = Math.round(params.downPayment + params.monthlyInstallment * params.months);
  const financedCapital = Math.max(0, params.cashPrice - params.downPayment);
  const monthlyRate = params.altAnnualReturnPct / 100 / 12;

  let invested = financedCapital;
  for (let m = 0; m < params.months; m++) {
    invested = invested * (1 + monthlyRate) - params.monthlyInstallment;
  }

  const netOpportunityAdvantage = Math.round(invested);
  const newDtiPct =
    params.userIncome > 0
      ? Math.round(((params.userExistingInstallments + params.monthlyInstallment) / params.userIncome) * 1000) / 10
      : 0;

  return {
    totalInstallmentPaid: totalPaid,
    extraNominalCost: totalPaid - params.cashPrice,
    netOpportunityAdvantage,
    recommendationAr:
      netOpportunityAdvantage > 0
        ? 'التقسيط + استثمار الكاش أوفر مالياً بشرط انضباط الأقساط.'
        : 'الدفع كاش أوفر لك من إجمالي تكلفة التقسيط.',
    newDtiPct,
    dtiSafe: newDtiPct <= 35,
  };
}
