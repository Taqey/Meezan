import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { GoldDto } from '@meezan/core/contracts/market/GoldDto';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from '@/lib/queries/keys';

export const useGold = () => useQuery({ queryKey: [...keys.market, 'gold'], queryFn: ({ signal }) => api.get<GoldDto>('/market/gold', { signal }) });
export const useGoldChart = (range: ChartRange | undefined) => useQuery({ queryKey: [...keys.market, 'gold', 'chart', range], enabled: range !== undefined, placeholderData: keepPreviousData, queryFn: ({ signal }) => api.get<ChartDto>('/market/gold/chart', { query: { range }, signal }) });
