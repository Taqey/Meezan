import type { DebtPayoffInput } from './DebtPayoffInput';
import type { DebtPayoffResult } from './DebtPayoffResult';
import { roundMoney } from '../money/roundMoney';
import { paymentsToClear } from './paymentsToClear';

export function debtPayoff({ balance, yearlyRate, payment, extra }: DebtPayoffInput): DebtPayoffResult {
  const rate = yearlyRate / 1200;
  const monthlyInterest = roundMoney(balance * rate);
  const time = paymentsToClear(balance, rate, payment);
  if (!Number.isFinite(time)) return { neverEnds: true, monthlyInterest };

  const fasterTime = paymentsToClear(balance, rate, payment + extra);
  const interest = time * payment - balance;
  return {
    neverEnds: false,
    monthlyInterest,
    months: Math.ceil(time),
    interest: roundMoney(interest),
    monthsWithExtra: Math.ceil(fasterTime),
    interestSaved: roundMoney(interest - (fasterTime * (payment + extra) - balance)),
  };
}
