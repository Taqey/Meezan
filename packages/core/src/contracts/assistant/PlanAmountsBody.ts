import type { InvestmentWay } from './InvestmentWay';

export interface PlanAmountsBody {
  monthly?: number;
  lumpSum?: number;
  way?: InvestmentWay;
}
