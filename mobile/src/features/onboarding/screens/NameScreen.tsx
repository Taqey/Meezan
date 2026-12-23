import { router } from 'expo-router';
import { NameQuestion } from '@/components/questions/NameQuestion';
import { useDraftProfile } from '@/lib/profile/draftProfileStore';
import { useStepDots } from '../hooks/useStepDots';

export function NameScreen() {
  const { firstName, lastName, update } = useDraftProfile();
  return <NameQuestion value={{ firstName, lastName }} middle={useStepDots(1)} onBack={() => router.back()} onDone={(name) => { update(name); router.push('/age'); }} />;
}
