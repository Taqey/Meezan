import type { PageDto } from '@meezan/core/contracts/common/PageDto';
import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { FundAboutDto } from '@meezan/core/contracts/market/FundAboutDto';
import type { FundCategoryDto } from '@meezan/core/contracts/market/FundCategoryDto';
import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import type { FundQuery } from '@meezan/core/contracts/market/FundQuery';
import type { FundRowDto } from '@meezan/core/contracts/market/FundRowDto';
import type { IndexRowDto } from '@meezan/core/contracts/market/IndexRowDto';
import type { MapTileDto } from '@meezan/core/contracts/market/MapTileDto';
import type { SearchDto } from '@meezan/core/contracts/market/SearchDto';
import type { SectorMediansDto } from '@meezan/core/contracts/market/SectorMediansDto';
import type { SectorRowDto } from '@meezan/core/contracts/market/SectorRowDto';
import type { ShariahReportDto } from '@meezan/core/contracts/market/ShariahReportDto';
import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import type { StockFacetsDto } from '@meezan/core/contracts/market/StockFacetsDto';
import type { StockQuery } from '@meezan/core/contracts/market/StockQuery';
import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import { api } from '@/lib/apiClient';

type Kind = 'stocks' | 'funds' | 'indices';

export const marketApi = {
  search: (q: string, signal?: AbortSignal) => api.get<SearchDto>('/market/search', { query: { q }, signal }),
  stocks: (query: StockQuery, signal?: AbortSignal) => api.get<PageDto<StockRowDto>>('/market/stocks', { query: { ...query }, signal }),
  facets: (query: StockQuery, signal?: AbortSignal) => api.get<StockFacetsDto>('/market/stocks/facets', { query: { ...query }, signal }),
  stock: (ticker: string, signal?: AbortSignal) => api.get<StockDetailDto>(`/market/stocks/${ticker}`, { signal }),
  shariah: (ticker: string, signal?: AbortSignal) => api.get<ShariahReportDto>(`/market/stocks/${ticker}/shariah`, { signal }),
  medians: (ticker: string, signal?: AbortSignal) => api.get<SectorMediansDto>(`/market/stocks/${ticker}/sector-medians`, { signal }),
  chart: (kind: Kind, code: string, range: ChartRange, signal?: AbortSignal) => api.get<ChartDto>(`/market/${kind}/${code}/chart`, { query: { range }, signal }),
  indices: (signal?: AbortSignal) => api.get<IndexRowDto[]>('/market/indices', { signal }),
  sectors: (signal?: AbortSignal) => api.get<SectorRowDto[]>('/market/sectors', { signal }),
  map: (of: string, signal?: AbortSignal) => api.get<MapTileDto[]>('/market/map', { query: { of }, signal }),
  fundCategories: (signal?: AbortSignal) => api.get<FundCategoryDto[]>('/market/funds/categories', { signal }),
  funds: (query: FundQuery, signal?: AbortSignal) => api.get<PageDto<FundRowDto>>('/market/funds', { query: { ...query }, signal }),
  fund: (code: string, signal?: AbortSignal) => api.get<FundDetailDto>(`/market/funds/${code}`, { signal }),
  fundAbout: (code: string, signal?: AbortSignal) => api.get<FundAboutDto>(`/market/funds/${code}/about`, { signal }),
};
