import type { NextStepDto } from '@meezan/core/contracts/assistant/NextStepDto';
import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';
import { router } from 'expo-router';
import { useMoveToEmergency } from '@/components/money/useMoveToEmergency';
import { useStepText } from '@/components/money/useStepText';
import { Btn } from '@/components/ui/Btn';
import { Panel } from '@/components/ui/Panel';
import { Txt } from '@/components/ui/Txt';
import { setupRoute } from '@/lib/money/setupRoute';
import { useLocale } from '@/providers/useLocale';

/** The one thing to do now, and the button that does it. */
export function NextStepPanel({ step, started, pending }: { step: NextStepDto; started: boolean; pending: readonly SetupStep[] }) {
  const { t } = useLocale();
  const text = useStepText()(step, { started });
  const { phase, move } = useMoveToEmergency();
  const act = () => {
    switch (step.code) {
      case 'setup': router.push(setupRoute(pending)); return;
      case 'recordIncome': router.push('/add-money'); return;
      case 'closeGap': router.push('/gap'); return;
      case 'coverOverspend': router.navigate('/home'); return;
      case 'slowExtras': router.navigate('/expenses'); return;
      case 'dueSoon': case 'payHighDebt': router.push('/commitments'); return;
      case 'fillEmergency': move(step.amount ?? 0); return;
      case 'saveAnything': router.push('/budget'); return;
      case 'startInvesting': router.push('/invest/questions'); return;
      case 'onTrack': router.push('/invest');
    }
  };
  return (
    <Panel style={{ paddingVertical: 18, marginTop: 4 }}>
      <Txt weight="semibold" color="panelMuted">{t('assistant.now')}</Txt>
      <Txt size={27} weight="display" color="onPanel" style={{ marginVertical: 4 }}>{text.title}</Txt>
      <Txt color="panelMuted" style={{ marginBottom: 16 }}>{text.note}</Txt>
      <Btn testID="step-action" kind="green" title={text.action} phase={phase} onPress={act} />
    </Panel>
  );
}
