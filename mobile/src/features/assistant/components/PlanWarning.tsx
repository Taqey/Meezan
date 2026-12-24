import { DEBT_RATES } from '@meezan/core/assistant/DEBT_RATES';
import type { NextStepDto } from '@meezan/core/contracts/assistant/NextStepDto';
import { Warn } from '@/components/ui/Warn';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

/** What comes before investing. The plan still shows under it. */
export function PlanWarning({ step }: { step: NextStepDto }) {
  const { t } = useLocale();
  const money = useMoney();
  const rate = isolate(formatPercent(step.rate ?? 0, { digits: 1 }));
  const kind = step.code === 'payHighDebt' ? ((step.rate ?? 0) > DEBT_RATES.high ? 'payHighDebt' : 'splitDebt') : step.code === 'fillEmergency' ? 'fillEmergency' : 'closeGap';
  return <Warn title={t(`plan.warn.${kind}`)} text={t(`plan.warn.${kind}Note`, { rate, amount: money(step.amount ?? 0) })} />;
}
