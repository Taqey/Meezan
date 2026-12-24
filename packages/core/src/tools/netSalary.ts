import type { Day } from '../contracts/common/Day';
import { roundMoney } from '../money/roundMoney';
import { salaryRules } from './salaryRules';
import { salaryTax } from './salaryTax';

/** The net of a monthly salary when all of it is insured and nothing else is deducted. */
export function netSalary({ gross, on }: { gross: number; on: Day }) {
  const rules = salaryRules.find((r) => r.from <= on) ?? salaryRules[salaryRules.length - 1]!;
  const insured = Math.min(rules.highestWage, Math.max(rules.lowestWage, gross));
  const insurance = roundMoney((insured * rules.insuredPercent) / 100);
  const tax = roundMoney(salaryTax((gross - insurance) * 12) / 12);
  return { net: roundMoney(gross - insurance - tax), insurance, tax, year: Number(rules.from.slice(0, 4)) };
}
