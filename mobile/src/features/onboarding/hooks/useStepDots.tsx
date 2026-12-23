import { Dots } from '@/components/ui/Dots';

const STEPS = 7;

/** Place among the seven registration questions. */
export function useStepDots(at: number) {
  return <Dots at={at} of={STEPS} />;
}
