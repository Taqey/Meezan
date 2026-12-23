import type { MoneyInHandInput } from './MoneyInHandInput';
import { roundMoney } from './roundMoney';

export function moneyInHand({ income, taken, expenses, commitmentsPaid, movedToSavings }: MoneyInHandInput): number {
  return roundMoney(income + taken - expenses - commitmentsPaid - movedToSavings);
}
