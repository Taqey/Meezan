import type { SavingsKind } from '@meezan/core/contracts/money/SavingsKind';
import { amountOwed } from '@meezan/core/money/amountOwed';
import { emergencyFund } from '@meezan/core/money/emergencyFund';
import { usualMonth } from '@meezan/core/money/usualMonth';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useAccount } from '@/lib/queries/useAccount';
import { useAssumptions } from '@/lib/queries/useAssumptions';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useHome } from '@/lib/queries/useHome';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useSavings } from '@/lib/queries/useSavings';

/** The user's own numbers for the tools. `ready` is false until the money questions are done. */
export function useMyMoney() {
  const setup = useMoneySetup().data;
  const home = useHome().data;
  const savings = useSavings().data ?? [];
  const commitments = useCommitments().data;
  const details = useAccount().data?.details;
  const assumptions = useAssumptions().data;
  const today = cairoToday();
  const income = setup?.usualIncome ?? 0;
  const essentials = setup?.essentials ?? 0;
  const monthlyReserve = commitments?.monthlyReserve ?? 0;
  const surplus = usualMonth({ usualIncome: income, essentials, monthlyReserve }).surplus;
  const usable = savings.filter((x) => x.countsForEmergency).reduce((sum, x) => sum + x.amount, 0);
  const of = (kind: SavingsKind) => savings.filter((x) => x.kind === kind).reduce((sum, x) => sum + x.amount, 0);
  const emergency = emergencyFund({ incomeKinds: details?.incomeKinds ?? ['salary'], dependants: details?.dependants ?? 0, hasSecondIncome: details?.hasSecondIncome, essentials, monthlyReserve, saved: usable, surplus });
  const owed = (withinMonths?: number) => (commitments?.items ?? []).reduce((sum, x) => sum + amountOwed({ ...x, today, withinMonths, paidReserve: x.isPaidThisMonth ? x.monthlyReserve : undefined }), 0);
  const extrasLeft = home ? Math.max(0, Math.min(home.limits.extrasLimit - home.limits.extrasSpent, home.inHand - home.reserved)) : 0;
  return {
    ready: home?.ready ?? false,
    assumptions,
    income,
    surplus,
    extrasLeft,
    savings: savings.reduce((sum, x) => sum + x.amount, 0),
    freeSavings: Math.max(0, usable - emergency.target),
    essentials,
    extras: setup?.extrasLimit ?? 0,
    reserve: monthlyReserve,
    usable,
    safeMonths: emergency.months,
    pounds: of('cash') + of('certificate'),
    foreign: of('currency'),
    spending: essentials + (setup?.extrasLimit ?? 0),
    debtYear: owed(12),
    debtAll: owed(),
  };
}

export type MyMoney = ReturnType<typeof useMyMoney>;
