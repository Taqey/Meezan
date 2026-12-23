import { router } from 'expo-router';
import { QuestionScreen } from '@/components/wizard/QuestionScreen';
import { useSetupFlow } from '@/lib/money/useSetupFlow';
import { useLocale } from '@/providers/useLocale';

export function SetupEssentialsScreen() {
  const { t } = useLocale();
  const flow = useSetupFlow('essentials');
  return (
    <QuestionScreen
      key={flow.setup ? 'ready' : 'waiting'} question={{ key: 'essentials', kind: 'amount', title: t('setup.essentials.title'), note: t('setup.essentials.note'), unit: t('common.poundsMonth'), quick: [5000, 10000, 15000, 20000], zeroOk: true }} value={flow.setup?.essentials} middle={flow.middle} end={flow.later}
      submit={flow.firstTime ? undefined : t('common.save')} phase={flow.busy ? 'busy' : 'idle'} onBack={() => router.back()} onAnswer={(value) => void flow.submit({ essentials: Number(value) })}
    />
  );
}
