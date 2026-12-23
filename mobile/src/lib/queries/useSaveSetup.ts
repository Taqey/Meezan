import type { MoneySetupBody } from '@meezan/core/contracts/money/MoneySetupBody';
import type { MoneySetupDto } from '@meezan/core/contracts/money/MoneySetupDto';
import { useQueryClient } from '@tanstack/react-query';
import { useCallback } from 'react';
import { api } from '@/lib/apiClient';
import { keys } from './keys';
import { useRefreshMoney } from './useRefreshMoney';

/** Saves the answered part and returns what is still missing. */
export function useSaveSetup(): (body: MoneySetupBody) => Promise<MoneySetupDto> {
  const client = useQueryClient();
  const refresh = useRefreshMoney();
  return useCallback(async (body) => {
    const next = await api.put<MoneySetupDto>('/money/setup', body);
    client.setQueryData(keys.setup, next);
    refresh();
    return next;
  }, [client, refresh]);
}
