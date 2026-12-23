import type { Day } from '../contracts/common/Day';

export interface NextStepInput {
  today: Day;
  setupDone: boolean;
  /** Of the running period. */
  income: number;
  /** Surplus of the usual month, negative for a shortfall. */
  usualSurplus: number;
  inHand: number;
  extrasSpent: number;
  extrasLimit: number;
  savingsExpected: number;
  savingsTarget: number;
  /** The nearest unpaid payment. */
  due?: { name: string; amount: number; on: Day };
  /** The debt with the highest rate. */
  topDebt?: { name: string; rate: number };
  emergencyTransfer: number;
  movedThisPeriod: boolean;
  planDone: boolean;
}
