import type { SizeBand } from './SizeBand';
import type { StockSort } from './StockSort';

export interface StockQuery {
  q?: string;
  shariah?: boolean;
  sectorId?: number[];
  index?: string;
  size?: SizeBand[];
  fair?: 'below' | 'above';
  profit?: 'profit' | 'loss';
  sort?: StockSort;
  page?: number;
  pageSize?: number;
}
