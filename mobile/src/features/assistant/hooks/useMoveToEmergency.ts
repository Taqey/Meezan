import { useErrorText } from '@/lib/errors/useErrorText';
import { undoMovement } from '@/lib/money/undoMovement';
import { useBusy } from '@/lib/motion/useBusy';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { assistantApi } from '../api/assistantApi';

/** The user moved the money themselves; Meezan writes it down and can undo it. */
export function useMoveToEmergency() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const { phase, run } = useBusy();
  const move = (amount: number) => void run(() => assistantApi.moveToEmergency(amount), ({ id }) => { refresh(); toast(t('assistant.moved'), { undo: id === undefined ? undefined : () => void undoMovement(id).then(refresh) }); }, (error) => toast(errorText(error)));
  return { phase, move };
}
