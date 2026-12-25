import { roundMoney } from '../money/roundMoney';

interface Input { balance: number; monthlyRate: number; minimumPercent: number; minimumAmount: number }

const LONGEST = 600;
/** Less than a pound left is paid with the last payment. */
const SETTLED = 1;

/** Paying only the minimum, against paying the first minimum every month. Interest is added before each payment. */
export function creditCardMinimum({ balance, monthlyRate, minimumPercent, minimumAmount }: Input) {
  const minimum = (owed: number) => Math.min(owed, Math.max((owed * minimumPercent) / 100, minimumAmount));
  const first = minimum(balance * (1 + monthlyRate / 100));
  const least = clear(balance, monthlyRate, minimum);
  const fixed = clear(balance, monthlyRate, (owed) => Math.min(owed, first));
  return {
    firstPayment: roundMoney(first),
    months: least?.months ?? null, interest: least ? roundMoney(least.paid - balance) : null,
    fixedMonths: fixed?.months ?? null, fixedInterest: fixed ? roundMoney(fixed.paid - balance) : null,
  };
}

/** Null when fifty years are not enough. */
function clear(balance: number, monthlyRate: number, payment: (owed: number) => number): { months: number; paid: number } | null {
  let [owed, paid, months] = [balance, 0, 0];
  while (owed > 0) {
    if (++months > LONGEST) return null;
    owed *= 1 + monthlyRate / 100;
    const pay = payment(owed);
    const left = owed - pay;
    paid += left < SETTLED ? owed : pay;
    owed = left < SETTLED ? 0 : left;
  }
  return { months, paid };
}
