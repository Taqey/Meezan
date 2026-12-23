import type { AllocationSlice } from './AllocationSlice';

export interface AssistantPlanResult {
  monthlySurplusEgp: number;
  dtiPercent: number;
  dtiStatus: 'safe' | 'caution' | 'high';
  emergencyTargetMonths: number;
  emergencyTargetEgp: number;
  emergencyCoveragePercent: number;
  stolScore: number;
  capacityCap: number;
  finalRiskScore: number;
  scenarioKey:
    | 'deficit'
    | 'critical_emergency'
    | 'high_debt'
    | 'short_horizon'
    | 'simplified_balanced'
    | 'pre_retirement'
    | 'balanced_growth';
  ruleNameAr: string;
  ruleNameEn: string;
  expectedNominalReturn: number;
  expectedRealReturn: number;
  allocations: AllocationSlice[];
}
