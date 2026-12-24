import type { MetricText } from './useMetricText';

interface RowProps {
  metric: MetricText | null;
}

/** Row props that say the same thing. The metric is a new object every time, so it is compared by its words. */
export function sameRow<T extends RowProps>(before: T, now: T): boolean {
  if (before.metric?.value !== now.metric?.value || before.metric?.note !== now.metric?.note) return false;
  return (Object.keys(now) as (keyof T)[]).every((key) => key === 'metric' || before[key] === now[key]);
}
