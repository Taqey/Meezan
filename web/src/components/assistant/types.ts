import type { BucketKey } from '@/lib/finance-engine';

export type DashTab = 'plan' | 'expenses' | 'holdings' | 'calculators';
export type CalculatorSubTab = 'financing' | 'realestate' | 'inflation' | 'goal';

export interface FundSummary {
  id: number;
  slug: string;
  nameAr: string;
  displayName?: string | null;
  assetManagerName?: string;
  assetManagerNameEn?: string;
  assetManagerNameAr?: string;
  typeNameAr?: string;
  currentPrice?: number | null;
  return1Y?: number | null;
  return3Y?: number | null;
  totalScore?: number | null;
  managementFee?: number | null;
  minimumInvestment?: string;
  isIslamic?: boolean;
  logoUrl?: string | null;
  localLogoPath?: string | null;
}

export interface AlternativeFundItem {
  rank: number;
  fund: FundSummary;
  ytdReturnPct?: number | null;
  oneYearReturnPct?: number | null;
  longTermLabelAr?: string | null;
  longTermReturnPct?: number | null;
  isNewFund?: boolean;
  fairScore?: number | null;
  shariahReviewNote?: string | null;
}

export interface RecommendedItem {
  bucket: BucketKey | string;
  fund: FundSummary;
  alternative?: FundSummary | null;
  alternatives?: AlternativeFundItem[];
  ytdReturnPct?: number | null;
  longTermLabelAr?: string | null;
  longTermReturnPct?: number | null;
  isNewFund?: boolean;
  fairScore?: number | null;
  altYtdReturnPct?: number | null;
  reasonAr?: string | null;
  shariahReviewNote?: string | null;
}

export interface PortfolioHolding {
  id: number;
  bucket: BucketKey | string;
  assetName: string;
  currentValueEgp: number;
}

export type MetricKey =
  | 'risk_score'
  | 'monthly_investable'
  | 'dti'
  | 'emergency_fund'
  | 'allocation_rule'
  | 'real_return'
  | 'gold_hedge'
  | 'fund_scoring';

export interface ReferenceLink {
  label: string;
  url: string;
  external?: boolean;
}

export interface MetricExplanation {
  key: MetricKey;
  titleAr: string;
  valueDisplay: string;
  whyItMattersAr: string;
  formulaAr: string;
  userCalculationAr: string;
  references: ReferenceLink[];
}
