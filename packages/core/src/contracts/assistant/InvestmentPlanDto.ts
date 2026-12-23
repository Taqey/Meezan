import type { AllocationDto } from './AllocationDto';
import type { InvestmentWay } from './InvestmentWay';
import type { NextStepDto } from './NextStepDto';
import type { RiskBand } from './RiskBand';

export interface InvestmentPlanDto {
  band: RiskBand;
  tolerance: number;
  capacity: number;
  score: number;
  capacityReasons: string[];
  ruleCode: string;
  allocations: AllocationDto[];
  suggestedMonthly: number;
  monthly: number;
  lumpSum: number;
  way: InvestmentWay;
  canPickStocks: boolean;
  stocksPercent: number;
  nominalReturn: number;
  realReturn: number;
  warning?: NextStepDto;
}
