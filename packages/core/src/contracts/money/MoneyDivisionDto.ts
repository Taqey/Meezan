import type { EmergencyPartDto } from './EmergencyPartDto';
import type { MonthTaskDto } from './MonthTaskDto';

/** reserved + emergency.amount + left = the money in hand. */
export interface MoneyDivisionDto {
  /** The commitments of the month in the order to do them. */
  tasks: MonthTaskDto[];
  /** Still in hand for them: not paid yet, or set aside. */
  reserved: number;
  /** Omitted when the fund is full and nothing moved this month. */
  emergency?: EmergencyPartDto;
  /** For the month. Negative when the commitments need more than what is there. */
  left: number;
  /** What spending took from it: the amount to cover. */
  toCover?: number;
  isFundFull?: boolean;
  /** The commitments take more than half of the income. */
  isOverHalf?: boolean;
}
