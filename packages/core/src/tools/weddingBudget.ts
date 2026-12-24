import { roundMoney } from '../money/roundMoney';

interface Input { costs: readonly number[]; saved: number; months: number }

/** Everything the wedding and the home need, spread over the months left. */
export function weddingBudget({ costs, saved, months }: Input) {
  const total = costs.reduce((sum, cost) => sum + cost, 0);
  const left = Math.max(0, total - saved);
  return { total: roundMoney(total), left: roundMoney(left), monthly: roundMoney(left / months), biggest: total > 0 ? costs.indexOf(Math.max(...costs)) : null };
}
