import { useQueryClient } from '@tanstack/react-query';
import { useLocalSearchParams } from 'expo-router';
import { QuestionScreen } from '@/components/wizard/QuestionScreen';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { goBack } from '@/lib/nav/goBack';
import { keys } from '@/lib/queries/keys';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { assistantApi } from '../api/assistantApi';
import { usePlan } from '../hooks/useAssistantData';

export function InvestAmountScreen() {
  const { t } = useLocale();
  const client = useQueryClient();
  const errorText = useErrorText();
  const { which = 'monthly' } = useLocalSearchParams<{ which?: 'monthly' | 'lumpSum' }>();
  const plan = usePlan().data;
  const { phase, run } = useBusy();
  const lump = which === 'lumpSum';
  return (
    <QuestionScreen
      key={plan ? 'ready' : 'waiting'} question={{ key: which, kind: 'amount', title: t(lump ? 'invest.lumpTitle' : 'invest.monthlyTitle'), note: t(lump ? 'invest.lumpNote' : 'invest.monthlyNote'), zeroOk: true, quick: lump ? [5000, 20000, 50000, 100000] : [1000, 3000, 5000, 10000] }}
      value={plan?.[which]} submit={t('common.save')} phase={phase} onBack={goBack} onAnswer={(value) => void run(() => assistantApi.setAmounts({ [which]: Number(value) }), (next) => { client.setQueryData(keys.plan, next); goBack(); }, (error) => toast(errorText(error)))}
    />
  );
}
