import { roundMoney } from '../money/roundMoney';

interface Input { amount: number; years: number; certificateRate: number; buyPrice: number; sellPrice: number }

/**
 * A certificate whose return is invested again every year, against gold after what is lost between the buying and the selling price of the same gram today.
 * growthNeeded is the yearly rise of gold that makes both equal: above it gold wins.
 */
export function goldOrCertificate({ amount, years, certificateRate, buyPrice, sellPrice }: Input) {
  const kept = buyPrice > 0 ? sellPrice / buyPrice : 0;
  const growth = (1 + certificateRate / 100) ** years;
  return {
    certificateEnd: roundMoney(amount * growth), goldToday: roundMoney(amount * kept), lostPercent: roundMoney((1 - kept) * 100),
    growthNeeded: kept > 0 ? roundMoney(((growth / kept) ** (1 / years) - 1) * 100) : null,
  };
}
