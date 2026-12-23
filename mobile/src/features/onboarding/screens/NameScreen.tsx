import { router } from 'expo-router';
import { NameQuestion } from '@/components/questions/NameQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { goBack } from '@/lib/nav/goBack';
import { useStepDots } from '../hooks/useStepDots';

export function NameScreen() {
  const { firstName, lastName, update } = useDraftProfile();
  return <NameQuestion value={{ firstName, lastName }} middle={useStepDots(1)} onBack={goBack} onDone={(name) => { update(name); router.push('/age'); }} />;
}
