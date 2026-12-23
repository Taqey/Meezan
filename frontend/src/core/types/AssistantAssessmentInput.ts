export interface AssistantAssessmentInput {
  monthlyNetIncomeEgp: number;
  essentialExpensesEgp: number;
  variableExpensesEgp: number;
  monthlyInstallmentsEgp: number;
  highInterestDebtEgp: number;
  highInterestAprPercent: number;
  emergencyCashEgp: number;
  age: number;
  incomeStability: 'stable' | 'moderate' | 'variable';
  supportsFamily: boolean;
  soleBreadwinner: boolean;
  behavioralScores: number[];
  liquidityNeed: 'certain' | 'possible' | 'no';
  horizon: 'lt2' | '2to3' | '3to5' | 'gt5';
  goldPreference: 'none' | 'standard';
  halalOnly: boolean;
  guidanceMode: 'hands_off' | 'self_directed';
  inflationRate?: number;
}
