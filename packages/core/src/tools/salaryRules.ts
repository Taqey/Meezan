import type { Day } from '../contracts/common/Day';

export interface SalaryRules { from: Day; insuredPercent: number; lowestWage: number; highestWage: number }

/**
 * What an employee pays for social insurance, newest first. The parts of 2027 are 9.5% pension, 1% end-of-service and 1% health.
 * Law 148 of 2019, articles 19, 36 and 70, and the yearly notices of the National Organization for Social Insurance: docs/tools-sources.md.
 */
export const salaryRules: readonly SalaryRules[] = [
  { from: '2027-01-01', insuredPercent: 11.5, lowestWage: 3200, highestWage: 19300 },
  { from: '2026-01-01', insuredPercent: 11, lowestWage: 2700, highestWage: 16700 },
];
