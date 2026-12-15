import type { ShariahMode } from '@/components/FundEntityPicker';
import type { FundCategoryNodeId, FundEntitySelection } from '@/lib/fund-display';
import type { SortDir, StockFilterState, StockSortField } from '@/lib/stock-valuation';

export type MarketTab = 'funds' | 'stocks' | 'indices' | 'sectors';

export interface FundRow {
  id: number;
  slug: string;
  nameAr: string;
  displayName?: string;
  nameEn?: string;
  assetManagerName?: string;
  assetManagerNameAr?: string;
  typeNameAr?: string;
  logoUrl?: string | null;
  currentPrice?: number | null;
  dailyChange?: number | null;
  return1Y?: number | null;
  managementFee?: number | null;
  riskLevel?: string | number;
  isIslamic?: boolean;
}

export interface StockRow {
  ticker: string;
  nameAr?: string;
  nameEn?: string;
  sectorNameAr?: string;
  closingPrice?: number | null;
  closePrice?: number | null;
  lastPrice?: number | null;
  changePct?: number | null;
  fairValue?: number | null;
  peRatio?: number | null;
  pbRatio?: number | null;
  shariahStatus?: string;
  weight?: number | null;
  marketCap?: number | null;
}

export interface IndexRow {
  code: string;
  nameAr: string;
  lastValue?: number | null;
  changePct?: number | null;
  shariahCompliancePct?: number | null;
  stockCount?: number;
  constituentCount?: number;
  constituentsCount?: number;
}

export interface SectorRow {
  id: number;
  nameAr: string;
  stockCount?: number;
  stocksCount?: number;
  shariahCompliancePct?: number | null;
  complianceRatePct?: number | null;
  averageChangePct?: number | null;
  marketCapTotal?: number | null;
  topContributorsJson?: string | null;
}

export interface MarketSnapshotItem {
  kind: string;
  code: string;
  value?: number | null;
  changePct?: number | null;
}

export interface ConstituentLite {
  ticker: string;
  nameAr?: string;
  weight?: number | null;
  closingPrice?: number | null;
  closePrice?: number | null;
  changePct?: number | null;
  marketCap?: number | null;
  shariahStatus?: string;
}

export interface MarketsNavSnapshot {
  tab: MarketTab;
  page: number;
  scrollY: number;
  search: string;
  shariahOnly: boolean;
  sortBy: string;
  fundShariahMode: ShariahMode;
  selectedCategories: FundCategoryNodeId[];
  selectedEntity: FundEntitySelection;
  stockFilters: StockFilterState;
  fundSort: { field: 'name' | 'price' | 'return1Y' | 'dailyChange'; dir: SortDir };
  stockSort: { field: StockSortField; dir: SortDir };
  indexSort: { field: 'name' | 'code' | 'value' | 'changePct' | 'count'; dir: SortDir };
  sectorSort: { field: 'name' | 'count' | 'compliance'; dir: SortDir };
  sectorsView: 'treemap' | 'table';
  indicesView: 'treemap' | 'table';
  savedAt: number;
}

export interface EnrichedFundMeta {
  effPrice: number | null;
  effReturn: number | null;
  shortName: string;
  effLogo: string | null;
}

export function formatMarketCap(val: number | null | undefined): string | null {
  if (val == null || !Number.isFinite(val) || val <= 0) return null;
  if (val >= 1e9) return `${(val / 1e9).toFixed(1)} مليار`;
  if (val >= 1e6) return `${(val / 1e6).toFixed(0)} مليون`;
  return val.toLocaleString('en-US', { maximumFractionDigits: 0 });
}
