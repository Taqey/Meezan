export interface SwsStockMetrics {
  price?: number | null;
  peRatio?: number | null;
  earningsGrowthPct?: number | null;
  revenueGrowthPct?: number | null;
  pegRatio?: number | null;
}

export interface StockValuationInput {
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
}

export interface ComputedStockValuation {
  price: number | null;
  pe: number | null;
  pb: number | null;
  peg: number | null;
  earningsGrowthPct: number | null;
  revenueGrowthPct: number | null;
  pegFairValue: number | null;
  grahamFairValue: number | null;
  listFairValue: {
    value: number | null;
    source: 'PEG' | 'جراهام' | null;
  };
}

export interface StockFilterState {
  maxPe: string;
  maxPb: string;
  maxPeg: string;
  minEarningsGrowth: string;
  minRevenueGrowth: string;
  sector: string;
  indexCode: string;
  undervaluedOnly: boolean;
}

export const EMPTY_STOCK_FILTERS: StockFilterState = {
  maxPe: '',
  maxPb: '',
  maxPeg: '',
  minEarningsGrowth: '',
  minRevenueGrowth: '',
  sector: '',
  indexCode: '',
  undervaluedOnly: false,
};

export function hasActiveStockFilters(f: StockFilterState): boolean {
  return Boolean(
    f.maxPe.trim() ||
      f.maxPb.trim() ||
      f.maxPeg.trim() ||
      f.minEarningsGrowth.trim() ||
      f.minRevenueGrowth.trim() ||
      f.sector.trim() ||
      f.indexCode.trim() ||
      f.undervaluedOnly
  );
}

export function countActiveStockFilters(f: StockFilterState): number {
  let c = 0;
  if (f.maxPe.trim()) c++;
  if (f.maxPb.trim()) c++;
  if (f.maxPeg.trim()) c++;
  if (f.minEarningsGrowth.trim()) c++;
  if (f.minRevenueGrowth.trim()) c++;
  if (f.sector.trim()) c++;
  if (f.indexCode.trim()) c++;
  if (f.undervaluedOnly) c++;
  return c;
}

export function computeStockValuation(
  stock: StockValuationInput,
  sws?: SwsStockMetrics | null
): ComputedStockValuation {
  const rawPrice = stock.closingPrice ?? stock.closePrice ?? stock.lastPrice ?? null;
  const price =
    rawPrice != null && rawPrice > 0
      ? rawPrice
      : sws?.price != null && sws.price > 0
      ? sws.price
      : null;

  const pe = stock.peRatio ?? sws?.peRatio ?? null;
  const pb = stock.pbRatio ?? null;
  const earningsGrowthPct = sws?.earningsGrowthPct ?? null;
  const revenueGrowthPct = sws?.revenueGrowthPct ?? null;

  const peg =
    sws?.pegRatio ??
    (pe != null && pe > 0 && earningsGrowthPct != null && earningsGrowthPct > 0
      ? pe / earningsGrowthPct
      : null);

  let pegFairValue: number | null = null;
  if (price != null && price > 0 && peg != null && peg > 0) {
    pegFairValue = price / peg;
  } else if (
    price != null &&
    price > 0 &&
    pe != null &&
    pe > 0 &&
    earningsGrowthPct != null &&
    earningsGrowthPct > 0
  ) {
    pegFairValue = (price / pe) * earningsGrowthPct;
  }

  let grahamFairValue: number | null = null;
  if (stock.fairValue != null && stock.fairValue > 0) {
    grahamFairValue = stock.fairValue;
  } else if (price != null && price > 0 && pe != null && pe > 0 && pb != null && pb > 0) {
    grahamFairValue = price * Math.sqrt(22.5 / (pe * pb));
  }

  const listFairValue: ComputedStockValuation['listFairValue'] =
    pegFairValue != null
      ? { value: pegFairValue, source: 'PEG' }
      : grahamFairValue != null
      ? { value: grahamFairValue, source: 'جراهام' }
      : { value: null, source: null };

  return {
    price,
    pe,
    pb,
    peg,
    earningsGrowthPct,
    revenueGrowthPct,
    pegFairValue,
    grahamFairValue,
    listFairValue,
  };
}

export function filterStocks<T extends StockValuationInput>(
  stocks: T[],
  swsMap: Record<string, SwsStockMetrics>,
  filters: StockFilterState,
  search: string,
  shariahOnly: boolean,
  indexTickers?: Set<string> | null
): T[] {
  const q = search.trim().toLowerCase();
  const maxPe = filters.maxPe.trim() ? Number(filters.maxPe) : null;
  const maxPb = filters.maxPb.trim() ? Number(filters.maxPb) : null;
  const maxPeg = filters.maxPeg.trim() ? Number(filters.maxPeg) : null;
  const minEg = filters.minEarningsGrowth.trim() ? Number(filters.minEarningsGrowth) : null;
  const minRg = filters.minRevenueGrowth.trim() ? Number(filters.minRevenueGrowth) : null;
  const sector = filters.sector.trim();
  const indexCode = filters.indexCode.trim();

  return stocks.filter((s) => {
    if (q) {
      const hay = `${s.ticker} ${s.nameAr || ''} ${s.nameEn || ''} ${s.sectorNameAr || ''}`.toLowerCase();
      if (!hay.includes(q)) return false;
    }

    if (shariahOnly) {
      const norm = (s.shariahStatus || '').toLowerCase().replace(/[-_ ]/g, '');
      if (norm !== 'compliant') return false;
    }

    if (sector && (s.sectorNameAr || 'عام') !== sector) return false;

    if (indexCode && indexTickers && !indexTickers.has(s.ticker.toUpperCase())) return false;

    const val = computeStockValuation(s, swsMap[s.ticker.toUpperCase()]);

    if (maxPe != null && Number.isFinite(maxPe)) {
      if (val.pe == null || val.pe <= 0 || val.pe > maxPe) return false;
    }
    if (maxPb != null && Number.isFinite(maxPb)) {
      if (val.pb == null || val.pb <= 0 || val.pb > maxPb) return false;
    }
    if (maxPeg != null && Number.isFinite(maxPeg)) {
      if (val.peg == null || val.peg <= 0 || val.peg > maxPeg) return false;
    }
    if (minEg != null && Number.isFinite(minEg)) {
      if (val.earningsGrowthPct == null || val.earningsGrowthPct < minEg) return false;
    }
    if (minRg != null && Number.isFinite(minRg)) {
      if (val.revenueGrowthPct == null || val.revenueGrowthPct < minRg) return false;
    }
    if (filters.undervaluedOnly) {
      if (val.listFairValue.value == null || val.price == null || val.listFairValue.value <= val.price) {
        return false;
      }
    }

    return true;
  });
}

export type SortDir = 'asc' | 'desc';
export type StockSortField =
  | 'changePct'
  | 'name'
  | 'sector'
  | 'price'
  | 'fairValue'
  | 'pe'
  | 'peg'
  | 'earningsGrowth';

export function sortStocks<T extends StockValuationInput>(
  stocks: T[],
  swsMap: Record<string, SwsStockMetrics>,
  field: StockSortField,
  dir: SortDir
): T[] {
  const mult = dir === 'asc' ? 1 : -1;
  return [...stocks].sort((a, b) => {
    if (field === 'changePct') {
      const ca = a.changePct ?? null;
      const cb = b.changePct ?? null;
      if (ca == null && cb == null) return 0;
      if (ca == null) return 1;
      if (cb == null) return -1;
      return (ca - cb) * mult;
    }
    if (field === 'name') {
      const na = a.nameAr || a.nameEn || a.ticker;
      const nb = b.nameAr || b.nameEn || b.ticker;
      return na.localeCompare(nb, 'ar') * mult;
    }
    if (field === 'sector') {
      const sa = a.sectorNameAr || 'عام';
      const sb = b.sectorNameAr || 'عام';
      return sa.localeCompare(sb, 'ar') * mult;
    }

    const va = computeStockValuation(a, swsMap[a.ticker.toUpperCase()]);
    const vb = computeStockValuation(b, swsMap[b.ticker.toUpperCase()]);
    const numA =
      field === 'price'
        ? va.price
        : field === 'fairValue'
        ? va.listFairValue.value
        : field === 'pe'
        ? va.pe
        : field === 'peg'
        ? va.peg
        : va.earningsGrowthPct;
    const numB =
      field === 'price'
        ? vb.price
        : field === 'fairValue'
        ? vb.listFairValue.value
        : field === 'pe'
        ? vb.pe
        : field === 'peg'
        ? vb.peg
        : vb.earningsGrowthPct;

    if (numA == null && numB == null) return 0;
    if (numA == null) return 1;
    if (numB == null) return -1;
    return (numA - numB) * mult;
  });
}
