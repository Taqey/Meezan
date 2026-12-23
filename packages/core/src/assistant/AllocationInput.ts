import type { RiskBand } from '../contracts/assistant/RiskBand';
import type { InvestmentPlanInput } from './InvestmentPlanInput';

export interface AllocationInput {
  plan: InvestmentPlanInput;
  band: RiskBand;
  score: number;
  /** What can be invested each month. */
  monthlyMoney: number;
}
