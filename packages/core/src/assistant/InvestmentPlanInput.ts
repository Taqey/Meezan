import type { Bucket } from '../contracts/assistant/Bucket';
import type { AssessmentAnswers } from './AssessmentAnswers';

export interface InvestmentPlanInput {
  answers: AssessmentAnswers;
  age: number;
  stableIncome: boolean;
  /** Supports a family with no other income at home. */
  soleBreadwinner: boolean;
  /** Saved for emergencies ÷ target. */
  emergencyCoverage: number;
  emergencyShare: number;
  usualSurplus: number;
  topDebtRate: number;
  /** The amount the user chose; the suggestion is used without it. */
  monthly?: number;
  lumpSum: number;
  returns: Record<Bucket, number>;
  inflation: number;
}
