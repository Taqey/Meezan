export type ExperienceMode = 'hands_off' | 'self_directed';
export type HorizonKey = 'short' | 'medium' | 'long' | 'under_2' | '2_to_3' | '3_to_5' | '6_to_10' | 'over_10';
export type BucketKey = 'fi' | 'capital_preservation' | 'balanced' | 'core' | 'gold' | 'sat';

export interface FinancialInput {
  age: number;
  monthlyIncome: number;
  monthlyEssentials: number;
  monthlyInstallments: number;
  monthlyWants: number;
  cashSavings: number;
  highInterestDebt: number;
  debtAprPct: number;
  dependents: boolean;
  riskTolerance: 'low' | 'medium' | 'high';
  horizon: HorizonKey;
  experienceMode: ExperienceMode;
  halalOnly: boolean;
  // Enhanced behavioral & scientific inputs (optional for backwards compatibility)
  behavioralScores?: [number, number, number, number, number, number, number];
  liquidityRisk?: 'yes' | 'maybe' | 'no';
  goldPreference?: 'not' | 'somewhat' | 'very';
  incomeStability?: 'stable' | 'medium' | 'unstable';
  soleEarner?: boolean;
  simplifiedBalancedMode?: boolean;
  inflationRatePct?: number;
}

export interface AllocationBucket {
  key: BucketKey;
  labelAr: string;
  pct: number;
  amountEgp: number;
  color: string;
}

export interface EmergencyPhase {
  nameAr: string;
  emPct: number;
  invPct: number;
  emAmountEgp: number;
  invAmountEgp: number;
  months: number | 'مستمر';
}

export interface FinancialPlanResult {
  monthlySurplus: number;
  savingsRatePct: number;
  dtiPct: number;
  dtiStatus: 'green' | 'yellow' | 'red';
  emergencyMonths: number;
  emergencyTargetEgp: number;
  emergencyGapEgp: number;
  emergencyCoveragePct: number;
  emergencyPhases: EmergencyPhase[];
  debtAlert: boolean;
  debtDecision: 'all' | 'half' | 'invest' | 'none';
  debtDecisionText: string;
  profileKey: 'conservative' | 'balanced' | 'aggressive';
  canUseSimplifiedBalanced: boolean;
  investorTypeAr: string;
  stol: number;
  cap: number;
  sScore: number;
  selectedRuleName: string;
  whyThisProfileAr: string;
  deficitNoteAr?: string;
  expectedReturnNominal: number;
  expectedReturnReal: number;
  buckets: AllocationBucket[];
  monthlyInvestableEgp: number;
}

export interface HoldingItem {
  bucket: BucketKey | string;
  currentValueEgp: number;
}

export interface RebalanceRow {
  bucket: BucketKey;
  labelAr: string;
  targetPct: number;
  actualPct: number;
  actualEgp: number;
  deltaEgp: number;
  driftAlert: boolean;
  suggestedNewContributionEgp: number;
}
