import { roundMoney } from '../money/roundMoney';

interface Input { usable: number; essentials: number; monthlyReserve: number; extras: number }

/** How long savings last with no income: essentials and instalments only, then with the usual extras. Null when nothing is spent. */
export function jobLoss({ usable, essentials, monthlyReserve, extras }: Input) {
  const strict = essentials + monthlyReserve;
  const usual = strict + extras;
  const months = (monthly: number) => (monthly > 0 ? Math.floor(usable / monthly) : null);
  return { monthly: roundMoney(strict), months: months(strict), usualMonths: months(usual) };
}
