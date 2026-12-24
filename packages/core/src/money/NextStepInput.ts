import type { Day } from '../contracts/common/Day';

export interface NextStepInput {
  today: Day;
  setupDone: boolean;
  /** Of the running period. */
  income: number;
  /** Surplus of the usual month, negative for a shortfall. */
  usualSurplus: number;
  /** What spending took from the money in hand and from the commitments. */
  toCover: number;
  extrasSpent: number;
  extrasLimit: number;
  savingsExpected: number;
  savingsTarget: number;
  /** The nearest unpaid payment. */
  due?: { name: string; amount: number; on: Day };
  /** The debt with the highest rate. */
  topDebt?: { name: string; rate: number };
  /** Still to move this period, as home shows it. */
  emergencyTransfer: number;
  /** The emergency fund covers a month, so a costly debt comes before the rest of it. */
  hasFirstMonth: boolean;
  /** What can go to the costly debt on top of its instalment. */
  extraForDebt: number;
  planDone: boolean;
}
