export type SimProfile = 'conservative' | 'balanced' | 'growth';

export interface OverviewFund {
  id: number;
  slug: string;
  nameAr: string;
  displayName?: string;
  assetManagerName?: string;
  assetManagerNameAr?: string;
  managerNameAr?: string;
  typeNameAr?: string;
  category?: string;
  return1Y?: number | null;
  isIslamic?: boolean;
  shariahCompliant?: boolean;
}

export interface OverviewIndex {
  code: string;
  nameAr: string;
  lastValue?: number | null;
  changePct?: number | null;
}

export interface OverviewData {
  totalFunds: number;
  totalStocks: number;
  totalIndices: number;
  topFunds: OverviewFund[];
  indices: OverviewIndex[];
}

export const MANIFESTO_WORDS =
  'الفلوس في مصر مش محتاجة تخمين ولا نصايح عشوائية؛ محتاجة خطة واضحة تحسبلك الكاش والقسط والشقة، وتحمي مدخراتك من التضخم بأفضل الصناديق الشرعية.'.split(' ');
