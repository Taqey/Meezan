import { router } from 'expo-router';
import { GenderQuestion } from '@/components/questions/GenderQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { useStepDots } from '../hooks/useStepDots';

export function GenderScreen() {
  const { gender, update } = useDraftProfile();
  return <GenderQuestion value={gender} middle={useStepDots(3)} onBack={() => router.back()} onDone={(value) => { update({ gender: value }); router.push('/income-kind'); }} />;
}
