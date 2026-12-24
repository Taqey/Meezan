import type { NextStepDto } from '../contracts/assistant/NextStepDto';
import type { NextStepInput } from './NextStepInput';
import { daysBetween } from './dates/daysBetween';
import { roundMoney } from './roundMoney';

const HIGH_RATE = 23;
const SOON_DAYS = 2;

/** One thing to do now: the first that applies. */
export function nextStep(input: NextStepInput): NextStepDto {
  const { usualSurplus, toCover, savingsExpected, savingsTarget, due, topDebt, emergencyTransfer } = input;
  if (!input.setupDone) return { code: 'setup' };
  if (input.income === 0) return { code: 'recordIncome' };
  if (usualSurplus < 0) return { code: 'closeGap', amount: -usualSurplus };
  if (toCover > 0) return { code: 'coverOverspend', amount: toCover };

  const extrasOver = roundMoney(input.extrasSpent - input.extrasLimit);
  if (extrasOver > 0) return { code: 'slowExtras', amount: extrasOver, savingsExpected, savingsTarget };
  if (due && daysBetween(input.today, due.on) <= SOON_DAYS) return { code: 'dueSoon', ...due };
  const isCostly = topDebt !== undefined && topDebt.rate > HIGH_RATE && usualSurplus > 0;
  if (isCostly && (input.hasFirstMonth || emergencyTransfer === 0)) return { code: 'payHighDebt', ...topDebt, amount: input.extraForDebt || undefined };
  if (emergencyTransfer > 0) return { code: 'fillEmergency', amount: emergencyTransfer };
  if (usualSurplus === 0) return { code: 'saveAnything' };
  return { code: input.planDone ? 'onTrack' : 'startInvesting' };
}
