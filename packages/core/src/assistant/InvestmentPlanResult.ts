import type { Bucket } from '../contracts/assistant/Bucket';
import type { NextStepDto } from '../contracts/assistant/NextStepDto';
import type { RiskBand } from '../contracts/assistant/RiskBand';
import type { PlanRuleCode } from './PlanRuleCode';

export interface InvestmentPlanResult {
  band: RiskBand;
  tolerance: number;
  capacity: number;
  score: number;
  capacityReasons: string[];
  ruleCode: PlanRuleCode;
  allocations: { bucket: Bucket; percent: number }[];
  suggestedMonthly: number;
  monthly: number;
  canPickStocks: boolean;
  stocksPercent: number;
  nominalReturn: number;
  realReturn: number;
  warning?: NextStepDto;
}
