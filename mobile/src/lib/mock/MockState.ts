import type { AlertDto } from '@meezan/core/contracts/account/AlertDto';
import type { FavouriteKind } from '@meezan/core/contracts/account/FavouriteKind';
import type { PersonalDetailsDto } from '@meezan/core/contracts/account/PersonalDetailsDto';
import type { UserSettingsDto } from '@meezan/core/contracts/account/UserSettingsDto';
import type { InvestmentWay } from '@meezan/core/contracts/assistant/InvestmentWay';
import type { PurchaseBody } from '@meezan/core/contracts/assistant/PurchaseBody';
import type { Day } from '@meezan/core/contracts/common/Day';
import type { SavedDecisionDto } from '@meezan/core/contracts/market/SavedDecisionDto';
import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import type { ExpenseDto } from '@meezan/core/contracts/money/ExpenseDto';
import type { IncomeSourceDto } from '@meezan/core/contracts/money/IncomeSourceDto';
import type { PaymentBody } from '@meezan/core/contracts/money/PaymentBody';
import type { SavingsBody } from '@meezan/core/contracts/money/SavingsBody';

export interface MockCommitment extends CommitmentBody {
  id: number;
  reservedSoFar: number;
  /** This month's payment, with what the commitment looked like before it. */
  paid?: { on: Day; reserve: number; amount: number; before: { nextDue: Day; paymentsLeft?: number; reservedSoFar: number } };
  payoutReceived?: boolean;
  /** The day this month's share was put aside. */
  setAside?: Day;
  /** Borrowed this month: asks for nothing before its own month. */
  startsAfter?: Day;
}

export interface MockMovement {
  id: number;
  on: Day;
  /** Money that came back from savings, a reserve or a loan, or money sent to savings. */
  way: 'taken' | 'moved' | 'shift';
  amount: number;
  /** What it changed in the emergency fund. */
  emergency?: number;
  savingsId?: number;
  commitmentId?: number;
  borrowed?: boolean;
}

/** Everything the mock server remembers about one person. */
export interface MockState {
  email: string;
  password: string;
  verified: boolean;
  twoFactor: boolean;
  details: PersonalDetailsDto;
  /** Moved from the old site and not completed yet. */
  needsDetails?: true;
  settings: UserSettingsDto;
  setupDay: Day;
  income: IncomeSourceDto[];
  payments: (PaymentBody & { id: number; carriedOver?: number; leftoverSavingsId?: number })[];
  expenses: ExpenseDto[];
  commitments: MockCommitment[];
  savings: (SavingsBody & { id: number })[];
  /** The emergency fund's own balance. */
  emergency: number;
  told?: number;
  essentialsKept?: boolean;
  movements: MockMovement[];
  closedPeriod?: Day;
  answers: Record<string, string | number>;
  monthly?: number;
  lumpSum: number;
  way: InvestmentWay;
  purchases: PurchaseBody[];
  decisions: SavedDecisionDto[];
  favourites: { kind: FavouriteKind; code: string }[];
  alerts: AlertDto[];
  picks: string[];
}
