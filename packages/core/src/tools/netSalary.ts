import type { Day } from '../contracts/common/Day';
import { roundMoney } from '../money/roundMoney';
import { salaryRules } from './salaryRules';
import { salaryTax } from './salaryTax';

/** Law 4 of 2021, article 8 of the martyrs' fund law: 5 in 10,000 of the wage of everyone under the labour law. The text names no exemption from tax for it. */
const FUND_PERCENT = 0.05;

/** The net of a monthly salary when all of it is insured and nothing else is deducted. */
export function netSalary({ gross, on }: { gross: number; on: Day }) {
  const rules = salaryRules.find((r) => r.from <= on) ?? salaryRules[salaryRules.length - 1]!;
  const insured = Math.min(rules.highestWage, Math.max(rules.lowestWage, gross));
  const insurance = roundMoney((insured * rules.insuredPercent) / 100);
  const tax = roundMoney(salaryTax((gross - insurance) * 12) / 12);
  const fund = roundMoney((gross * FUND_PERCENT) / 100);
  return { net: roundMoney(gross - insurance - tax - fund), insurance, tax, fund, year: Number(rules.from.slice(0, 4)) };
}
