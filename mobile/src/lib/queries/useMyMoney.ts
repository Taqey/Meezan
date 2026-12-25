import type { SavingsKind } from '@meezan/core/contracts/money/SavingsKind';
import { zakatableSavings } from '@meezan/core/gold/zakatableSavings';
import { amountOwed } from '@meezan/core/money/amountOwed';
import { emergencyFund } from '@meezan/core/money/emergencyFund';
import { usualMonth } from '@meezan/core/money/usualMonth';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useAccount } from '@/lib/queries/useAccount';
import { useAssumptions } from '@/lib/queries/useAssumptions';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useEmergency } from '@/lib/queries/useEmergency';
import { useHome } from '@/lib/queries/useHome';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useSavings } from '@/lib/queries/useSavings';

/** The user's own numbers for the tools. `ready` is false until the money questions are done. */
export function useMyMoney() {
  const setup = useMoneySetup().data;
  const home = useHome().data;
  const savingsRead = useSavings().data;
  const savings = savingsRead ?? [];
  const commitments = useCommitments().data;
  const details = useAccount().data?.details;
  const assumptions = useAssumptions().data;
  const today = cairoToday();
  const income = setup?.usualIncome ?? 0;
  const essentials = setup?.essentials ?? 0;
  const monthlyReserve = commitments?.monthlyReserve ?? 0;
  const surplus = usualMonth({ usualIncome: income, essentials, monthlyReserve }).surplus;
  const fund = useEmergency().data;
  const usable = fund?.saved ?? 0;
  const inSavings = savings.reduce((sum, x) => sum + x.amount, 0);
  const forZakat = zakatableSavings(savings, assumptions?.gold21);
  // Within reach in days, without breaking or selling anything slowly.
  const reachable = savings.filter((x) => x.kind === 'cash' || x.kind === 'currency' || x.place === 'moneyMarket').reduce((sum, x) => sum + x.amount, 0);
  const of = (kind: SavingsKind) => savings.filter((x) => x.kind === kind).reduce((sum, x) => sum + x.amount, 0);
  const emergency = emergencyFund({ incomeKinds: details?.incomeKinds ?? ['salary'], dependants: details?.dependants ?? 0, hasSecondIncome: details?.hasSecondIncome, essentials, monthlyReserve, usualIncome: income, saved: usable });
  const owed = (withinMonths?: number) => (commitments?.items ?? []).reduce((sum, x) => sum + amountOwed({ ...x, today, withinMonths, paidReserve: x.isPaidThisMonth ? x.monthlyReserve : undefined }), 0);
  const extrasLeft = home ? Math.max(0, Math.min(home.limits.extrasLimit - home.limits.extrasSpent, home.division?.left ?? home.inHand)) : 0;
  return {
    ready: home?.ready ?? false,
    /** Everything a question starts from has arrived. */
    settled: assumptions !== undefined && savingsRead !== undefined && fund !== undefined,
    assumptions,
    income,
    surplus,
    extrasLeft,
    /** Everything the person has put away, the emergency fund with it: for zakat and long-term totals. */
    savings: inSavings + usable,
    /** The same for zakat: without worn jewellery, and with gold by weight at the announced price. */
    zakatable: forZakat.counted + usable,
    wornGold: forZakat.worn,
    freeSavings: Math.max(0, reachable - Math.max(0, emergency.target - usable)),
    essentials,
    extras: setup?.extrasLimit ?? 0,
    reserve: monthlyReserve,
    /** The emergency fund. */
    usable,
    /** The emergency fund with what can be taken out in days: no certificates, gold or shares. */
    reachable: reachable + usable,
    safeMonths: emergency.months,
    pounds: of('cash') + of('certificate') + usable,
    foreign: of('currency'),
    spending: essentials + (setup?.extrasLimit ?? 0),
    debtYear: owed(12),
    debtAll: owed(),
  };
}

export type MyMoney = ReturnType<typeof useMyMoney>;
