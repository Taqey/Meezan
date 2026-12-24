import type { PageDto } from '@meezan/core/contracts/common/PageDto';
import type { OptimizeBody } from '@meezan/core/contracts/market/OptimizeBody';
import type { OptimizeDto } from '@meezan/core/contracts/market/OptimizeDto';
import type { RankDto } from '@meezan/core/contracts/market/RankDto';
import type { SectorRowDto } from '@meezan/core/contracts/market/SectorRowDto';
import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import { api } from '@/lib/apiClient';

const WHOLE_PAGE = 50;

export const portfolioApi = {
  optimize: (body: OptimizeBody) => api.post<OptimizeDto>('/portfolio/optimize', body),
  rank: (tickers: string[]) => api.post<RankDto>('/portfolio/rank', { tickers }),
  sectors: (signal?: AbortSignal) => api.get<SectorRowDto[]>('/market/sectors', { signal }),
  /** The largest companies first. No sector has more than one page. */
  stocks: async (sectorId: number, signal?: AbortSignal) => (await api.get<PageDto<StockRowDto>>('/market/stocks', { query: { sectorId: [sectorId], sort: 'size', page: 1, pageSize: WHOLE_PAGE }, signal })).items,
};
