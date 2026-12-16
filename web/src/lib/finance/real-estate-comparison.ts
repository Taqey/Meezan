export function computeRealEstateComparison(params: {
  propertyPrice: number;
  downPayment: number;
  monthlyMortgage: number;
  monthlyRent: number;
  years: number;
  propertyAppreciationPct: number;
  investReturnPct: number;
}) {
  let propValue = params.propertyPrice;
  let renterPortfolio = params.downPayment;
  let breakEvenYear: number | null = null;

  const rProp = params.propertyAppreciationPct / 100;
  const rInv = params.investReturnPct / 100;

  for (let y = 1; y <= params.years; y++) {
    propValue *= 1 + rProp;
    const annualDiff = Math.max(0, params.monthlyMortgage - params.monthlyRent) * 12;
    renterPortfolio = (renterPortfolio + annualDiff) * (1 + rInv);
    if (breakEvenYear === null && propValue >= renterPortfolio) {
      breakEvenYear = y;
    }
  }

  return {
    buyEquityEgp: Math.round(propValue),
    rentPortfolioEgp: Math.round(renterPortfolio),
    winner: propValue >= renterPortfolio ? 'buy' : 'rent',
    breakEvenYear,
  };
}
