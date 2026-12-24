import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import { Disclosure } from '@/components/ui/Disclosure';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { usePlanLines } from '../hooks/usePlanLines';

export function PlanHow({ plan }: { plan: InvestmentPlanDto }) {
  const { t } = useLocale();
  const lines = usePlanLines();
  return <Disclosure title={t('common.howComputed')}>{lines(plan).map((line) => <Txt key={line} line={1.6}>{line}</Txt>)}</Disclosure>;
}
