export type FundRangeKey = '1W' | '1M' | '3M' | '6M' | 'YTD' | '1Y' | '3Y' | '5Y';

export interface FundPricePoint {
  date: string;
  price: number;
}

export interface FundAllocationItem {
  label: string;
  rangeText: string;
  maxPct: number;
  minPct?: number;
  operator?: 'range' | 'gte' | 'lte' | 'exact';
  isDefensive?: boolean;
  note?: string;
  color: string;
}

export interface AllocationScenarioSlice {
  label: string;
  pct: number;
  color: string;
  officialLimit: string;
  note?: string;
  mergedDetails?: Array<{ label: string; officialLimit: string; note?: string }>;
}

export interface AllocationScenarios {
  isFlexible: boolean;
  normal: AllocationScenarioSlice[];
  defensive: AllocationScenarioSlice[];
  flexibilitySummary?: string;
}

export interface ProspectusLink {
  label: string;
  url: string;
}

export interface ParsedFundDescription {
  introParagraphs: string[];
  allocations: FundAllocationItem[];
  otherBullets: string[];
  prospectusUrl?: string;
  additionalProspectusUrls?: ProspectusLink[];
}

export interface CuratedFundPolicy {
  prospectusUrl?: string;
  additionalProspectusUrls?: ProspectusLink[];
  sourceUrl?: string;
  introParagraphs?: string[];
  allocations?: Omit<FundAllocationItem, 'color'>[];
  otherBullets?: string[];
}


export const ALLOCATION_COLORS = ['#10b981', '#38bdf8', '#d4a14a', '#8b5cf6', '#f43f5e', '#14b8a6'];
