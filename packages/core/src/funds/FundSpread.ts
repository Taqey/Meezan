import type { FundLimitDto } from '../contracts/market/FundLimitDto';

export interface FundPart {
  /** More than one when the prospectus leaves the split between them to the manager. */
  limits: readonly FundLimitDto[];
  /** The place of the first of them in the list, so a colour stays with its kind. */
  at: number;
  percent: number;
}

export interface FundSpread {
  usual: readonly FundPart[];
  /** Null when the fund has no room to move. */
  rough: readonly FundPart[] | null;
}
