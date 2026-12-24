import type { StockRefusal } from './StockRefusal';

export interface RefusedStockDto {
  ticker: string;
  name: string;
  reason: StockRefusal;
}
