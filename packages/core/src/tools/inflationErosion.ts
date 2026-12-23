import type { InflationErosionInput } from './InflationErosionInput';
import { roundMoney } from '../money/roundMoney';

export function inflationErosion({ amount, inflation, years }: InflationErosionInput) {
  const growth = (1 + inflation / 100) ** years;
  const worth = amount / growth;
  return { worth: roundMoney(worth), lost: roundMoney(amount - worth), needed: roundMoney(amount * growth) };
}
