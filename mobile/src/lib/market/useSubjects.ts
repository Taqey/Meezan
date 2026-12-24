import type { PageDto } from '@meezan/core/contracts/common/PageDto';
import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import type { FundRowDto } from '@meezan/core/contracts/market/FundRowDto';
import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from '@/lib/queries/keys';
import type { Subject, SubjectKind } from './Subject';

const PAGE = 30;
const root = { stock: 'stocks', fund: 'funds' } as const;

/** Pages outside the market read the same data under the same cache keys. */
export const useSubjectStock = (ticker: string | undefined) => useQuery({ queryKey: [...keys.market, 'stock', ticker], enabled: !!ticker, queryFn: ({ signal }) => api.get<StockDetailDto>(`/market/stocks/${ticker}`, { signal }) });
export const useSubjectFund = (code: string | undefined) => useQuery({ queryKey: [...keys.market, 'fund', code], enabled: !!code, queryFn: ({ signal }) => api.get<FundDetailDto>(`/market/funds/${code}`, { signal }) });
export const useSubjectChart = (kind: SubjectKind, code: string, range: ChartRange | undefined) => useQuery({ queryKey: [...keys.market, 'chart', root[kind], code, range], enabled: !!range, queryFn: ({ signal }) => api.get<ChartDto>(`/market/${root[kind]}/${code}/chart`, { query: { range }, signal }) });

/** The first screenful for a search. */
export const useSubjectList = (kind: SubjectKind, q: string, enabled: boolean) => useQuery({
  queryKey: [...keys.market, 'subjects', kind, q], enabled, placeholderData: keepPreviousData,
  queryFn: async ({ signal }): Promise<Subject[]> => {
    const query = { q: q || undefined, sort: 'name', page: 1, pageSize: PAGE };
    if (kind === 'stock') return (await api.get<PageDto<StockRowDto>>('/market/stocks', { query, signal })).items.map((x) => ({ kind, code: x.ticker, name: x.name, logo: x.logo }));
    return (await api.get<PageDto<FundRowDto>>('/market/funds', { query, signal })).items.map((x) => ({ kind, code: x.code, name: x.name, logo: x.logo }));
  },
});
