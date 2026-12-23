import type { FundListItemDto } from './FundListItemDto';
import type { IndexSummaryDto } from './IndexSummaryDto';

export interface PublicOverviewDto {
  totalFunds: number;
  shariahFunds: number;
  totalStocks: number;
  shariahStocks: number;
  totalIndices: number;
  topFunds: FundListItemDto[];
  indices: IndexSummaryDto[];
}
