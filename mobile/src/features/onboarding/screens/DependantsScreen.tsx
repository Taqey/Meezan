import { router } from 'expo-router';
import { YesNoQuestion } from '@/components/questions/YesNoQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { useStepDots } from '../hooks/useStepDots';

export function DependantsScreen() {
  const { t } = useLocale();
  const { dependants, update } = useDraftProfile();
  return (
    <YesNoQuestion
      title={t('dependants.title')} note={t('dependants.note')} value={dependants === undefined ? undefined : dependants > 0} middle={useStepDots(5)} onBack={goBack}
      onDone={(yes) => { update(yes ? { dependants: dependants || 1 } : { dependants: 0, hasSecondIncome: null }); router.push(yes ? '/dependants-count' : '/first-result'); }}
    />
  );
}
