export interface RentVsBuyInput {
  propertyPriceEgp: number;
  downPaymentPercent: number;
  monthlyRentEgp: number;
  monthlyInstallmentEgp: number;
  years: number;
  propertyAppreciationPercent: number;
  investmentReturnPercent: number;
}

export interface RentVsBuyResult {
  projectedPropertyValueEgp: number;
  projectedRenterPortfolioEgp: number;
  winner: 'buy' | 'rent';
  differenceEgp: number;
}

export function calculateRentVsBuy(input: RentVsBuyInput): RentVsBuyResult {
  const years = Math.max(1, Math.min(30, input.years));
  const propGrowth = Math.max(0, input.propertyAppreciationPercent) / 100;
  const invRate = Math.max(0, input.investmentReturnPercent) / 100;

  const projectedPropertyValueEgp = input.propertyPriceEgp * Math.pow(1 + propGrowth, years);

  let renterPortfolio = input.propertyPriceEgp * (Math.max(0, input.downPaymentPercent) / 100);
  const monthlyInvRate = Math.pow(1 + invRate, 1 / 12) - 1;
  for (let m = 0; m < years * 12; m++) {
    const diff = input.monthlyInstallmentEgp - input.monthlyRentEgp;
    renterPortfolio = Math.max(0, renterPortfolio * (1 + monthlyInvRate) + diff);
  }

  const winner = projectedPropertyValueEgp >= renterPortfolio ? 'buy' : 'rent';
  return {
    projectedPropertyValueEgp,
    projectedRenterPortfolioEgp: renterPortfolio,
    winner,
    differenceEgp: Math.abs(projectedPropertyValueEgp - renterPortfolio),
  };
}
