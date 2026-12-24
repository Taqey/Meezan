import { router } from 'expo-router';
import { GenderQuestion } from '@/components/questions/GenderQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { goBack } from '@/lib/nav/goBack';
import { useStepDots } from '../hooks/useStepDots';

export function GenderScreen() {
  const { gender, update } = useDraftProfile();
  return <GenderQuestion value={gender} middle={useStepDots(3)} onBack={goBack} onDone={(value) => { update({ gender: value }); router.push('/income-kind'); }} />;
}
