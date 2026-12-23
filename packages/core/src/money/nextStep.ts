import type { NextStepDto } from '../contracts/assistant/NextStepDto';
import type { NextStepInput } from './NextStepInput';
import { daysBetween } from './dates/daysBetween';
import { roundMoney } from './roundMoney';

const HIGH_RATE = 23;
const SOON_DAYS = 2;

/** One thing to do now: the first that applies. */
export function nextStep(input: NextStepInput): NextStepDto {
  const { usualSurplus, inHand, savingsExpected, savingsTarget, due, topDebt, emergencyTransfer } = input;
  if (!input.setupDone) return { code: 'setup' };
  if (input.income === 0) return { code: 'recordIncome' };
  if (usualSurplus < 0) return { code: 'closeGap', amount: -usualSurplus };
  if (inHand < 0) return { code: 'coverOverspend', amount: -inHand };

  const extrasOver = roundMoney(input.extrasSpent - input.extrasLimit);
  if (extrasOver > 0) return { code: 'slowExtras', amount: extrasOver, savingsExpected, savingsTarget };
  if (due && daysBetween(input.today, due.on) <= SOON_DAYS) return { code: 'dueSoon', ...due };
  if (topDebt && topDebt.rate > HIGH_RATE && emergencyTransfer < usualSurplus) return { code: 'payHighDebt', ...topDebt };
  if (emergencyTransfer > 0 && !input.movedThisPeriod) return { code: 'fillEmergency', amount: emergencyTransfer };
  if (usualSurplus === 0) return { code: 'saveAnything' };
  return { code: input.planDone ? 'onTrack' : 'startInvesting' };
}
