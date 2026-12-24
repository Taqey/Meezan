import type { PersonalDetailsDto } from '@meezan/core/contracts/account/PersonalDetailsDto';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { goBack } from '@/lib/nav/goBack';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { profileApi } from '../api/profileApi';

/** Saves one changed answer. Age, income kind and dependants move the emergency fund, so every number is read again. */
export function useSaveDetails(details: PersonalDetailsDto) {
  const { t } = useLocale();
  const refresh = useRefreshMoney();
  const errorText = useErrorText();
  const { phase, run } = useBusy();
  const save = (change: Partial<PersonalDetailsDto>) => void run(() => profileApi.update({ ...details, ...change }), () => { refresh(); goBack(); toast(t('common.saved')); }, (cause) => toast(errorText(cause)));
  return { phase, save };
}
