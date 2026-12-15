export interface StockSearchItem {
  id: number;
  ticker: string;
  nameAr?: string;
  nameEn?: string;
  isActive?: boolean;
  sectorId?: number | null;
}

export interface FundSearchItem {
  id: number;
  nameAr: string;
  nameEn?: string;
  descriptionAr?: string;
  isIslamic?: boolean;
  isFeatured?: boolean;
  managementFee?: number | null;
}

export interface SystemSettingItem {
  id?: number;
  key: string;
  value: string;
  description?: string | null;
  updatedAt?: string;
}

export interface LearnRow {
  id: number;
  slug: string;
  trackTitleAr: string;
  titleAr: string;
}

export interface ScrapeJobLive {
  processedCount?: number;
  totalStocks?: number;
  succeededCount?: number;
  failedCount?: number;
  percentComplete?: number;
  currentStockTicker?: string | null;
  elapsedSeconds?: number;
  estimatedSecondsRemaining?: number | null;
}

export interface ScrapeJobEntry {
  jobKey: string;
  status: string;
  live?: ScrapeJobLive | null;
  finishedAt?: string | null;
  errorReason?: string | null;
}

export interface ScrapeStatusResponse {
  status: string;
  live?: ScrapeJobLive | null;
  lastRun?: {
    runAt?: string;
    finishedAt?: string;
    durationSeconds?: number;
    totalStocks?: number;
    succeededStocks?: number;
    failedStocks?: number;
    triggeredBy?: string;
    hadErrors?: boolean;
  } | null;
  jobs?: Record<string, ScrapeJobEntry>;
}

export interface FundSyncRunItem {
  id: number;
  runAt: string;
  finishedAt?: string | null;
  status: number;
  totalFunds: number;
  updatedFunds: number;
  failedFunds: number;
  skippedFunds: number;
  errorSummary?: string | null;
  triggeredBy?: string | null;
  mode?: string | null;
  durationSeconds?: number | null;
}

export interface ActivityLogItem {
  id: string;
  time: string;
  title: string;
  detail: string;
  tone: 'ok' | 'err' | 'info';
}
