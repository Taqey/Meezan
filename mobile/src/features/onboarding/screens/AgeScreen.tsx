import { router } from 'expo-router';
import { AgeQuestion } from '@/components/questions/AgeQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { goBack } from '@/lib/nav/goBack';
import { useStepDots } from '../hooks/useStepDots';

export function AgeScreen() {
  const { age, update } = useDraftProfile();
  return <AgeQuestion value={age ?? 30} middle={useStepDots(2)} onBack={goBack} onDone={(value) => { update({ age: value }); router.push('/gender'); }} />;
}
