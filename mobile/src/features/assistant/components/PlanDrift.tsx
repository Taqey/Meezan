import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { Fact } from '@/components/ui/Fact';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Warn } from '@/components/ui/Warn';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';
import { planDrift } from '../hooks/planRows';
import type { PlanRow } from '../hooks/planRows';

/** What was bought beside the plan, and where the next purchase should go. Never a sale. */
export function PlanDrift({ rows }: { rows: readonly PlanRow[] }) {
  const { t } = useLocale();
  const drift = planDrift(rows);
  if (!drift) return null;
  const percent = (v: number) => isolate(formatPercent(v, { digits: 1 }));
  return (
    <View>
      <Heading title={t('plan.bought')} />
      <Card style={{ marginTop: 0, paddingHorizontal: 18, paddingVertical: 8 }}>{drift.list.map((x, i) => <Fact key={x.bucket} first={!i} title={t(`bucket.${x.bucket}`)} value={t('plan.driftOf', { now: percent(x.now), target: percent(x.target) })} />)}</Card>
      {drift.behind ? <Warn title={t('plan.drift')} text={t('plan.driftNote', { bucket: t(`bucket.${drift.behind}`) })} /> : <Hint text={t('plan.onPlan')} style={{ marginTop: 8 }} />}
    </View>
  );
}
