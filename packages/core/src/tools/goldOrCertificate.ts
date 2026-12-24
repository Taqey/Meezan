import { roundMoney } from '../money/roundMoney';

interface Input { amount: number; years: number; certificateRate: number; goldGrowth: number; workmanshipPercent: number; resalePercent: number }

/** A certificate that pays its return out, against gold after what is lost in buying and selling. A positive difference means gold is better. */
export function goldOrCertificate({ amount, years, certificateRate, goldGrowth, workmanshipPercent, resalePercent }: Input) {
  const kept = (1 / (1 + workmanshipPercent / 100)) * (1 - resalePercent / 100);
  const certificateEnd = amount * (1 + (certificateRate * years) / 100);
  const goldEnd = amount * kept * (1 + goldGrowth / 100) ** years;
  return {
    certificateEnd: roundMoney(certificateEnd), goldEnd: roundMoney(goldEnd), difference: roundMoney(goldEnd - certificateEnd),
    growthNeeded: roundMoney((((1 + (certificateRate * years) / 100) / kept) ** (1 / years) - 1) * 100),
  };
}
