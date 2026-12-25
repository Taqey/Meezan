import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { FundQuery } from '@meezan/core/contracts/market/FundQuery';
import type { StockQuery } from '@meezan/core/contracts/market/StockQuery';
import { keepPreviousData, useInfiniteQuery, useQuery } from '@tanstack/react-query';
import { keys } from '@/lib/queries/keys';
import { marketApi } from '../api/marketApi';

const PAGE = 30;
const nextPage = (last: { page: number; pageSize: number; totalItems: number }) => (last.page * last.pageSize < last.totalItems ? last.page + 1 : undefined);

/** Reads of the market. Lists come a screenful at a time and stay in memory, so going back finds the same place. */
export const useSearch = (q: string) => useQuery({ queryKey: [...keys.market, 'search', q], enabled: q.length > 0, placeholderData: keepPreviousData, queryFn: ({ signal }) => marketApi.search(q, signal) });
export const useStockPages = (query: StockQuery, enabled = true) => useInfiniteQuery({ queryKey: [...keys.market, 'stocks', query], enabled, initialPageParam: 1, getNextPageParam: nextPage, queryFn: ({ pageParam, signal }) => marketApi.stocks({ ...query, page: pageParam, pageSize: PAGE }, signal) });
export const useStockCount = (query: StockQuery, enabled = true) => useQuery({ queryKey: [...keys.market, 'count', query], enabled, placeholderData: keepPreviousData, queryFn: ({ signal }) => marketApi.stocks({ ...query, page: 1, pageSize: 1 }, signal), select: (page) => page.totalItems });
export const useFacets = (query: StockQuery, enabled: boolean) => useQuery({ queryKey: [...keys.market, 'facets', query], enabled, placeholderData: keepPreviousData, queryFn: ({ signal }) => marketApi.facets(query, signal) });
export const useStock = (ticker: string) => useQuery({ queryKey: [...keys.market, 'stock', ticker], queryFn: ({ signal }) => marketApi.stock(ticker, signal) });
export const useShariah = (ticker: string, enabled: boolean) => useQuery({ queryKey: [...keys.market, 'shariah', ticker], enabled, queryFn: ({ signal }) => marketApi.shariah(ticker, signal) });
export const useMedians = (ticker: string, enabled: boolean) => useQuery({ queryKey: [...keys.market, 'medians', ticker], enabled, queryFn: ({ signal }) => marketApi.medians(ticker, signal) });
export const useChart = (kind: 'stocks' | 'funds' | 'indices', code: string, range: ChartRange, enabled: boolean) => useQuery({ queryKey: [...keys.market, 'chart', kind, code, range], enabled, placeholderData: keepPreviousData, queryFn: ({ signal }) => marketApi.chart(kind, code, range, signal) });
export const useIndices = () => useQuery({ queryKey: [...keys.market, 'indices'], queryFn: ({ signal }) => marketApi.indices(signal) });
export const useSectors = () => useQuery({ queryKey: [...keys.market, 'sectors'], queryFn: ({ signal }) => marketApi.sectors(signal) });
export const useMap = (of: string, enabled: boolean) => useQuery({ queryKey: [...keys.market, 'map', of], enabled, queryFn: ({ signal }) => marketApi.map(of, signal) });
export const useFundCategories = () => useQuery({ queryKey: [...keys.market, 'fundCategories'], queryFn: ({ signal }) => marketApi.fundCategories(signal) });
export const useFundPages = (query: FundQuery, enabled = true) => useInfiniteQuery({ queryKey: [...keys.market, 'funds', query], enabled, initialPageParam: 1, getNextPageParam: nextPage, queryFn: ({ pageParam, signal }) => marketApi.funds({ ...query, page: pageParam, pageSize: PAGE }, signal) });
export const useFund = (code: string) => useQuery({ queryKey: [...keys.market, 'fund', code], queryFn: ({ signal }) => marketApi.fund(code, signal) });
export const useFundAbout = (code: string) => useQuery({ queryKey: [...keys.market, 'fundAbout', code], queryFn: ({ signal }) => marketApi.fundAbout(code, signal) });
