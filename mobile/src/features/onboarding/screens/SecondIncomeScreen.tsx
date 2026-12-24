import { router } from 'expo-router';
import { YesNoQuestion } from '@/components/questions/YesNoQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { useStepDots } from '../hooks/useStepDots';

export function SecondIncomeScreen() {
  const { t } = useLocale();
  const { hasSecondIncome, update } = useDraftProfile();
  return <YesNoQuestion title={t('secondIncome.title')} note={t('secondIncome.note')} no={t('secondIncome.no')} value={hasSecondIncome ?? undefined} middle={useStepDots(7)} onBack={goBack} onDone={(yes) => { update({ hasSecondIncome: yes }); router.push('/first-result'); }} />;
}
