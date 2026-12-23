import type { FundSort } from './FundSort';

export interface FundQuery {
  category?: string;
  shariah?: boolean;
  q?: string;
  sort?: FundSort;
  page?: number;
  pageSize?: number;
}
