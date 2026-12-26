import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';

/** How the split came out, in sentences. Shown under "how is it worked out" and printed in the PDF. */
export function usePlanLines(): (plan: InvestmentPlanDto) => string[] {
  const { t } = useLocale();
  const percent = (v: number) => isolate(formatPercent(v, { digits: 1 }));
  return (plan) => [
    t('plan.how.score', { tolerance: plan.tolerance, capacity: plan.capacity, score: plan.score }),
    t('plan.how.bandWhy', { band: t(`band.${plan.band}`), score: plan.score }),
    ...(plan.capacityReasons[0] ? [t('plan.how.reason', { reason: t(`reason.${plan.capacityReasons[0]}` as TextKey) })] : []),
    t(`rule.${plan.ruleCode}` as TextKey),
    t('plan.how.return', { nominal: percent(plan.nominalReturn), real: percent(plan.realReturn) }),
  ];
}
