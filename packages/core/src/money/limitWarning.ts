import type { LimitWarningDto } from '../contracts/money/LimitWarningDto';
import type { LimitWarningInput } from './LimitWarningInput';
import type { ThreeLimitsResult } from './ThreeLimitsResult';
import { roundMoney } from './roundMoney';
import { threeLimits } from './threeLimits';

/** Only the write that crosses a line, or goes further past the extras limit, warns. Without income there are no limits. */
export function limitWarning({ before, after }: LimitWarningInput): LimitWarningDto | undefined {
  if (after.income === 0) return undefined;
  const old = threeLimits(before);
  const now = threeLimits(after);
  const { savingsExpected, savingsTarget } = now;

  const extrasOver = overExtras(now);
  if (extrasOver > Math.max(0, overExtras(old))) return { code: 'extrasOverLimit', over: extrasOver, savingsExpected, savingsTarget };

  const essentialsOver = overEssentials(now);
  if (essentialsOver > 0 && overEssentials(old) <= 0) return { code: 'essentialsOver80', over: essentialsOver, savingsExpected, savingsTarget };
  return undefined;
}

function overExtras(limits: ThreeLimitsResult): number {
  return roundMoney(limits.extrasSpent - limits.extrasLimit);
}

function overEssentials(limits: ThreeLimitsResult): number {
  return roundMoney(limits.essentialsNeed - limits.income * 0.8);
}
