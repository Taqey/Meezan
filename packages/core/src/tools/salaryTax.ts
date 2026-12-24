import { roundMoney } from '../money/roundMoney';

/** Law 7 of 2024, article 8: upper end of each band and its rate. Official text: docs/tools-sources.md. */
const BANDS = [[40000, 0], [55000, 10], [70000, 15], [200000, 20], [400000, 22.5], [Infinity, 25]] as const;

/** Above each income the lowest bands disappear and their money joins the next one. */
const LOST_BANDS = [[600000, 0], [700000, 1], [800000, 2], [900000, 3], [1200000, 4]] as const;

/** Law 7 of 2024, article 13: free of tax every year. */
const PERSONAL_EXEMPTION = 20000;

/** Yearly tax on a yearly salary after social insurance. */
export function salaryTax(yearly: number): number {
  const income = Math.floor(Math.max(0, yearly - PERSONAL_EXEMPTION) / 10) * 10;
  const lost = LOST_BANDS.find(([upTo]) => income <= upTo)?.[1];
  if (lost === undefined) return roundMoney(1200000 * 0.25 + (income - 1200000) * 0.275);
  let [tax, from] = [0, 0];
  for (const [upTo, rate] of BANDS.slice(lost)) {
    if (income <= from) break;
    tax += ((Math.min(income, upTo) - from) * rate) / 100;
    from = upTo;
  }
  return roundMoney(tax);
}
