export interface FairValueMethodItem {
  methodName?: string;
  name?: string;
  value?: number | null;
  fairValue?: number | null;
  isExcluded?: boolean;
}

export interface ShariahOpinionItem {
  id?: number;
  sourceKey?: number;
  sourceKeyName?: string;
  status?: string | null;
  percentage?: number | null;
  note?: string | null;
}

export interface ShariahMetricsData {
  zakat?: number | null;
  spHaramEarningPercentage?: number | null;
  haramEarningsPercentage?: number | null;
  aaoifiHaramEarningPerShare?: number | null;
  loansPercentage?: number | null;
  interestBearingDebtRatio?: number | null;
  fairValueValuation?: number | null;
  bookValue?: number | null;
  categoryAr?: string | null;
  coreActivityCompliant?: boolean | null;
  isCompliantActivity?: boolean | null;
  isCompliantAaoifi?: boolean | null;
  isCompliantSp?: boolean | null;
}

export interface StockMarketData {
  ticker: string;
  nameAr?: string;
  nameEn?: string;
  sectorNameAr?: string;
  closingPrice?: number | null;
  high?: number | null;
  low?: number | null;
  eps?: number | null;
  bookValue?: number | null;
  fairValue?: number | null;
  fairValueMethods?: FairValueMethodItem[] | null;
  peRatio?: number | null;
  pbRatio?: number | null;
  pegRatio?: number | null;
  earningsGrowthRate?: number | null;
  shariahStatus?: string;
  shariahPct?: number | null;
  activityCompliant?: boolean | null;
  activityClassification?: string | null;
  shariahOpinions?: ShariahOpinionItem[] | null;
  shariahMetrics?: ShariahMetricsData | null;
}

export interface SupportResistance {
  pivot?: number | null;
  pivotPoint?: number | null;
  support1?: number | null;
  support2?: number | null;
  resistance1?: number | null;
  resistance2?: number | null;
  s1?: number | null;
  s2?: number | null;
  r1?: number | null;
  r2?: number | null;
  isCalculatedFallback?: boolean;
  sourceLabel?: string;
}

export interface SwsGrowthEntry {
  price?: number | null;
  peRatio?: number | null;
  earningsGrowthPct?: number | null;
  revenueGrowthPct?: number | null;
  pegRatio?: number | null;
}

export const SOURCE_LABELS_AR: Record<string, string> = {
  HalalBourse: 'بورصة حلال',
  Musaffa: 'مصفّى',
  Kashif: 'كاشف',
  FaisalBank: 'بنك فيصل الإسلامي',
  EGX33: 'مؤشر EGX 33',
  AlRajhi: 'الراجحي المالية',
  Yaqeen: 'يقين',
};

export function statusLabelAr(status?: string | null): { text: string; tone: 'good' | 'bad' | 'warn' | 'muted' } {
  const s = (status || '').toLowerCase().replace(/[-_ ]/g, '');
  if (s === 'compliant' || s === 'halal') return { text: 'متوافق', tone: 'good' };
  if (s === 'noncompliant' || s === 'haram') return { text: 'غير متوافق', tone: 'bad' };
  if (s === 'doubtful' || s === 'mixed') return { text: 'مختلط / مراجعة', tone: 'warn' };
  return { text: 'غير متاح', tone: 'muted' };
}

export function computeClassicPivot(high: number, low: number, close: number): SupportResistance {
  const pivot = (high + low + close) / 3;
  const r1 = 2 * pivot - low;
  const s1 = 2 * pivot - high;
  const r2 = pivot + (high - low);
  const s2 = pivot - (high - low);
  return {
    pivot,
    support1: Math.max(0.01, s1),
    support2: Math.max(0.01, s2),
    resistance1: r1,
    resistance2: r2,
    isCalculatedFallback: true,
  };
}
