export interface UserPortfolioHoldingDto {
  id: number;
  assetType: string;
  label: string;
  tickerOrSlug?: string | null;
  currentValueEgp: number;
  quantity?: number | null;
  maturityDate?: string | null;
}
