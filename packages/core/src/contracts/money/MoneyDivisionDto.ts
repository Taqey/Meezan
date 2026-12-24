import type { EmergencyPartDto } from './EmergencyPartDto';

/** reserved + emergency.amount + left = the money in hand. */
export interface MoneyDivisionDto {
  /** This month's part of every commitment that is not paid yet. */
  reserved: number;
  /** Omitted when the fund is full and nothing moved this month. */
  emergency?: EmergencyPartDto;
  /** For the month. Negative when the commitments need more than what is there. */
  left: number;
  /** What spending took from it: the amount to cover. */
  toCover?: number;
}
