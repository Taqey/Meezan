import type { RankDto } from '@meezan/core/contracts/market/RankDto';
import type { RankRowDto } from '@meezan/core/contracts/market/RankRowDto';
import { View } from 'react-native';
import { ChoiceBox } from '@/components/ui/ChoiceBox';
import { Disclosure } from '@/components/ui/Disclosure';
import { Hint } from '@/components/ui/Hint';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { isolateName } from '@/lib/i18n/isolateName';
import { useLocale } from '@/providers/useLocale';
import { RefusedStocks } from './RefusedStocks';

const MOVE = 10;
const percent = (n: number, digits = 0) => isolate(formatPercent(n, { digits }));

interface RankStepProps {
  rank: RankDto;
  kept?: string;
  onKeep(row: RankRowDto): void;
}

/** The user's own shares in the order of the calculation, each with why. It says who is higher, never which to buy. */
export function RankStep({ rank: { rows, refused, safeRate }, kept, onKeep }: RankStepProps) {
  const { t } = useLocale();
  const byMarket = rows.find((r) => r.marketPlace === 1);
  const why = (r: RankRowDto) => [
    r.expectedReturn > safeRate ? t('rank.above', { expected: percent(r.expectedReturn), safe: percent(safeRate) }) : t('rank.below', { expected: percent(r.expectedReturn), safe: percent(safeRate) }),
    t('rank.risk', { volatility: percent(r.volatility) }),
    r.beta > 0 ? t('rank.market', { move: percent(MOVE), own: percent(r.beta * MOVE, 1) }) : t('rank.noMarket'),
  ];
  return (
    <View style={{ marginTop: 16, gap: 10 }}>
      {rows.map((r, i) => {
        const on = r.ticker === kept;
        const quiet = on ? 'onAccent' : 'muted';
        return (
          <ChoiceBox key={r.ticker} on={on} testID={`rank-${r.ticker}`} label={[`${i + 1}. ${r.name}`, i ? '' : t('rank.first'), ...why(r)].filter(Boolean).join('. ')} onPress={() => onKeep(r)} style={{ paddingVertical: 14 }}>
            <View style={{ flexDirection: 'row', flexWrap: 'wrap', alignItems: 'baseline', columnGap: 8 }}>
              <Txt size={18} weight="display" color={on ? 'onAccent' : 'text'}>{`${isolate(String(i + 1))}. ${r.name}`}</Txt>
              {i ? null : <Txt size={14.5} weight="semibold" color={on ? 'onAccent' : 'positive'}>{t('rank.first')}</Txt>}
            </View>
            {why(r).map((line) => <Txt key={line} size={15} color={quiet} line={1.5}>{line}</Txt>)}
          </ChoiceBox>
        );
      })}
      <RefusedStocks refused={refused} />
      {rows.length ? (
        <Disclosure title={t('common.howComputed')} style={{ marginTop: 4 }}>
          <Txt line={1.6}>{t('rank.how', { safe: percent(safeRate) })}</Txt>
          {byMarket && byMarket !== rows[0] ? <Txt line={1.6}>{t('rank.byMarket', { name: isolateName(byMarket.name) })}</Txt> : null}
          <Txt line={1.6}>{t('simplifier.expected')}</Txt>
        </Disclosure>
      ) : null}
      <Hint text={t('simplifier.foot')} style={{ marginTop: 0 }} />
    </View>
  );
}
