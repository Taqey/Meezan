import { Donut } from '@/components/charts/Donut';
import { Legend } from '@/components/charts/Legend';
import { Card } from '@/components/ui/Card';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { bucketColor } from '../hooks/planRows';
import type { PlanRow } from '../hooks/planRows';

export function PlanDonut({ rows, amount, withLump }: { rows: readonly PlanRow[]; amount: number; withLump: boolean }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  return (
    <Card style={{ paddingHorizontal: 18, paddingVertical: 14, marginTop: 14 }}>
      <Donut slices={rows.map((r) => ({ key: r.bucket, value: r.percent, color: c[bucketColor[r.bucket]] }))}>
        {amount ? <><Txt size={15} weight="semibold" align="center">{t(withLump ? 'plan.monthAndLump' : 'plan.everyMonth')}</Txt><Txt size={25} weight="display" align="center">{money(amount)}</Txt></> : <Txt size={20} weight="display" align="center">{t('plan.split')}</Txt>}
      </Donut>
      <Legend items={rows.map((r) => ({ key: r.bucket, name: t(`bucket.${r.bucket}`), color: c[bucketColor[r.bucket]], percent: formatPercent(r.percent), value: amount ? money((amount * r.percent) / 100) : undefined }))} />
    </Card>
  );
}
