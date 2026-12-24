import type { DivideMoneyInput } from './DivideMoneyInput';
import type { DivideMoneyResult } from './DivideMoneyResult';
import { floorTo50 } from './floorTo50';
import { roundMoney } from './roundMoney';

/** Commitments first, then the emergency fund, and the rest is for the month. The three always add up to the money in hand. */
export function divideMoney({ income, inHand, reserved, emergencyDue, notIncome }: DivideMoneyInput): DivideMoneyResult {
  const free = Math.max(0, inHand - reserved - notIncome);
  const emergency = emergencyDue <= free ? emergencyDue : floorTo50(free);
  const left = roundMoney(inHand - reserved - emergency);
  // Money that has not arrived yet was not overspent.
  const toCover = left < 0 && income >= reserved ? -left : Math.max(0, -inHand);
  return { reserved, emergency, left, toCover };
}
