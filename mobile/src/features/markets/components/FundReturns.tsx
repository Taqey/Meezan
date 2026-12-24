import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { Change } from '@/components/ui/Change';
import { Hint } from '@/components/ui/Hint';
import { Txt } from '@/components/ui/Txt';
import { useLocale } from '@/providers/useLocale';

/** This year first and larger, then the last six and three months. A fund that opened this year is counted from its first price, and says so. */
export function FundReturns({ fund }: { fund: FundDetailDto }) {
  const { t } = useLocale();
  const young = fund.returnYtd !== undefined && !fund.chartRanges.includes('thisYear');
  const figures = [[t('fund.ytd'), fund.returnYtd, 26], [t('fund.return6M'), fund.return6M, 18], [t('fund.return3M'), fund.return3M, 18]] as const;
  return (
    <Card style={{ paddingVertical: 16 }}>
      <View style={{ flexDirection: 'row', alignItems: 'flex-end', gap: 12 }}>
        {figures.map(([title, value, size], i) => (
          <View key={title} accessible style={{ flex: i ? 1 : 1.35, minWidth: 0 }}>
            <Txt size={14.5} color="muted" line={1.45}>{title}</Txt>
            <Change value={value} size={size} align="start" />
          </View>
        ))}
      </View>
      {young ? <Hint text={t('fund.sinceFirst')} /> : null}
    </Card>
  );
}
