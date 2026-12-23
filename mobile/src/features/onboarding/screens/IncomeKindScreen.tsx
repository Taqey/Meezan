import { router } from 'expo-router';
import { IncomeKindQuestion } from '@/components/questions/IncomeKindQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { useStepDots } from '../hooks/useStepDots';

export function IncomeKindScreen() {
  const { incomeKinds, update } = useDraftProfile();
  return <IncomeKindQuestion value={incomeKinds} middle={useStepDots(4)} onBack={() => router.back()} onDone={(value) => { update({ incomeKinds: value }); router.push('/dependants'); }} />;
}
