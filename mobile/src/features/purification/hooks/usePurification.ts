import type { PurificationBody } from '@meezan/core/contracts/market/PurificationBody';
import type { PurificationDto } from '@meezan/core/contracts/market/PurificationDto';
import { useQueries, useQuery } from '@tanstack/react-query';
import { api } from '@/lib/apiClient';
import { keys } from '@/lib/queries/keys';

export type Method = PurificationBody['method'];
export const methods: readonly Method[] = ['musaffa', 'sp', 'aaoifi', 'faisal'];

const ask = (body: PurificationBody) => ({ queryKey: [...keys.market, 'purification', body], queryFn: () => api.post<PurificationDto>('/market/purification', body) });

/** Which methods the server has a rate for: asked with zeros, so only a missing rate can come back. */
export function useMethods(ticker: string | undefined) {
  const answers = useQueries({ queries: methods.map((method) => ({ ...ask({ ticker: ticker ?? '', method, dividends: 0, capitalGain: 0, shares: 1, daysHeld: 1 }), enabled: !!ticker })) });
  return {
    failed: answers.find((a) => a.isError && !a.data)?.error,
    retry: () => answers.forEach((a) => { if (a.isError) void a.refetch(); }),
    ready: answers.every((a) => a.data),
    list: methods.map((method, i) => ({ method, available: answers[i]?.data?.missing.length === 0, rate: answers[i]?.data?.rate })),
  };
}

export const usePurification = (body: PurificationBody | null) => useQuery({ ...ask(body ?? { ticker: '', method: 'musaffa' }), enabled: body !== null });
