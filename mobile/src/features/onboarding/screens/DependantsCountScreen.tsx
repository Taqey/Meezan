import { router } from 'expo-router';
import { DependantsCountQuestion } from '@/components/questions/DependantsCountQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { goBack } from '@/lib/nav/goBack';
import { useStepDots } from '../hooks/useStepDots';

export function DependantsCountScreen() {
  const { dependants, update } = useDraftProfile();
  return <DependantsCountQuestion value={dependants ?? 1} middle={useStepDots(6)} onBack={goBack} onDone={(value) => { update({ dependants: value }); router.push('/second-income'); }} />;
}
