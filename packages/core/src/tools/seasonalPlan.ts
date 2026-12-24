import { roundMoney } from '../money/roundMoney';

interface Season { amount: number; months: number }

/** Money to put aside every month so each season finds its share ready. It drops as seasons pass. */
export function seasonalPlan({ seasons }: { seasons: readonly Season[] }) {
  const coming = seasons.filter((s) => s.amount > 0);
  const nearest = coming.length ? Math.min(...coming.map((s) => s.months)) : null;
  const monthly = (from: number) => coming.filter((s) => s.months > from).reduce((sum, s) => sum + s.amount / s.months, 0);
  return { total: roundMoney(coming.reduce((sum, s) => sum + s.amount, 0)), monthly: roundMoney(monthly(0)), nearest, monthlyAfter: nearest === null ? 0 : roundMoney(monthly(nearest)) };
}
