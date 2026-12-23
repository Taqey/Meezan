export interface StockListItemDto {
  ticker: string;
  nameAr?: string | null;
  nameEn?: string | null;
  indices: string[];
  shariahStatus?: string | null;
  closingPrice?: number | null;
  changePct?: number | null;
  fairValue?: number | null;
  priceComparison?: string | null;
  fairValueDiffPct?: number | null;
  currency?: string | null;
  sectorNameAr?: string | null;
  peRatio?: number | null;
  pbRatio?: number | null;
  weight?: number | null;
  weightIndexCode?: string | null;
  purificationPct?: number | null;
  marketCap?: number | null;
}
