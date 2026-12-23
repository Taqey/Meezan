import type { Day } from '../common/Day';
import type { StepCode } from './StepCode';

export interface NextStepDto {
  code: StepCode;
  amount?: number;
  name?: string;
  rate?: number;
  on?: Day;
  savingsExpected?: number;
  savingsTarget?: number;
}
