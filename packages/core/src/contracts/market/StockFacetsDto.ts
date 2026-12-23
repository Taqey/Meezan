import type { FacetDto } from './FacetDto';

export interface StockFacetsDto {
  shariah: number;
  size: FacetDto[];
  fair: FacetDto[];
  profit: FacetDto[];
  index: FacetDto[];
  sector: FacetDto[];
  withoutFairValue: number;
  withoutPe: number;
  withoutSize: number;
  withoutProfit: number;
}
