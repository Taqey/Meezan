import type { FundRowDto } from './FundRowDto';
import type { StockRowDto } from './StockRowDto';

export interface SearchDto {
  stocks: StockRowDto[];
  stocksTotal: number;
  funds: FundRowDto[];
  fundsTotal: number;
}
