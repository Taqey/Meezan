import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import { Disclosure } from '@/components/ui/Disclosure';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';

export function PlanHow({ plan }: { plan: InvestmentPlanDto }) {
  const { t } = useLocale();
  const percent = (v: number) => isolate(formatPercent(v, { digits: 1 }));
  return (
    <Disclosure title={t('common.howComputed')}>
      <Txt line={1.6}>{t('plan.how.score', { tolerance: plan.tolerance, capacity: plan.capacity, score: plan.score })}</Txt>
      {plan.capacityReasons[0] ? <Txt line={1.6}>{t('plan.how.reason', { reason: t(`reason.${plan.capacityReasons[0]}` as TextKey) })}</Txt> : null}
      <Txt line={1.6}>{t(`rule.${plan.ruleCode}` as TextKey)}</Txt>
      <Txt line={1.6}>{t('plan.how.return', { nominal: percent(plan.nominalReturn), real: percent(plan.realReturn) })}</Txt>
    </Disclosure>
  );
}
