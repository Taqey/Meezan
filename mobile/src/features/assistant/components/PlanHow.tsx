import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import { Disclosure } from '@/components/ui/Disclosure';
import { SourceLinks } from '@/components/ui/SourceLinks';
import type { SourceItem } from '@/components/ui/SourceLinks';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';
import { usePlanLines } from '../hooks/usePlanLines';

const PLAN_SOURCES: readonly SourceItem[] = [
  { label: 'sources.cfa', url: 'https://www.cfainstitute.org/' },
  { label: 'sources.vanguard', url: 'https://investor.vanguard.com/investor-resources-education/education/model-portfolio-allocation' },
  { label: 'sources.bogleheads', url: 'https://www.bogleheads.org/wiki/Asset_allocation' },
  { label: 'sources.wgc', url: 'https://www.gold.org/goldhub/research/relevance-of-gold-as-a-strategic-asset' },
  { label: 'sources.aaoifi', url: 'https://aaoifi.com/' },
  { label: 'sources.darAlIfta', url: 'https://www.dar-alifta.org/' },
  { label: 'sources.cbe', url: 'https://www.cbe.org.eg/' },
];

export function PlanHow({ plan }: { plan: InvestmentPlanDto }) {
  const { t } = useLocale();
  const lines = usePlanLines();
  return (
    <Disclosure title={t('common.howComputed')}>
      {lines(plan).map((line) => <Txt key={line} line={1.6}>{line}</Txt>)}
      <SourceLinks items={PLAN_SOURCES} />
    </Disclosure>
  );
}
