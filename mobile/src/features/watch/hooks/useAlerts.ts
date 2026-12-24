import type { AlertDto } from '@meezan/core/contracts/account/AlertDto';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useErrorText } from '@/lib/errors/useErrorText';
import { keys } from '@/lib/queries/keys';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { watchApi } from '../api/watchApi';

export function useAlerts() {
  const { t } = useLocale();
  const client = useQueryClient();
  const errorText = useErrorText();
  const query = useQuery({ queryKey: keys.alerts, queryFn: ({ signal }) => watchApi.alerts(signal) });
  const change = (next: (list: AlertDto[]) => AlertDto[], work: Promise<unknown>, said?: string) => {
    client.setQueryData<AlertDto[]>(keys.alerts, (list = []) => next(list));
    work.then(() => { if (said) toast(said); }, (error: unknown) => { toast(errorText(error)); void client.invalidateQueries({ queryKey: keys.alerts }); });
  };
  return {
    query,
    turn: (id: number, isOn: boolean) => change((list) => list.map((x) => (x.id === id ? { ...x, isOn } : x)), watchApi.switch(id, isOn)),
    remove: (id: number) => change((list) => list.filter((x) => x.id !== id), watchApi.remove(id), t('alerts.deleted')),
  };
}
