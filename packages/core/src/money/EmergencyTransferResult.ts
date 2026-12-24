import type { EmergencyFact } from '../contracts/money/EmergencyFact';

export interface EmergencyTransferResult {
  /** Of the income, after every fact. */
  percent: number;
  /** For the whole month, moved or not. */
  planned: number;
  /** Planned and not moved yet. */
  due: number;
  /** The half that goes to a costly debt instead. */
  forDebt: number;
  facts: EmergencyFact[];
}
