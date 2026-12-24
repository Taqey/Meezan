import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { View } from 'react-native';
import { Group } from '@/components/ui/Group';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Row } from '@/components/ui/Row';
import { Txt } from '@/components/ui/Txt';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';
import type { FigureKey } from '../hooks/stockFigures';

/** Two estimates side by side, each with how far the price is from it. */
export function FairValueCard({ stock, onOpen }: { stock: StockDetailDto; onOpen(key: FigureKey): void }) {
  const { t } = useLocale();
  const row = (method: 'peg' | 'graham') => {
    const fair = stock.fair.find((f) => f.method === method);
    const gap = fair ? isolate(formatPercent(Math.abs(fair.gapPct))) : '';
    return (
      <Row
        key={method} testID={`fair-${method}`} chevron={false} title={t(method === 'peg' ? 'fair.byPeg' : 'fair.byGraham')} note={fair?.growthPct === undefined ? undefined : t('fair.growth', { n: isolate(formatPercent(fair.growthPct)) })} onPress={() => onOpen(method === 'peg' ? 'fairPeg' : 'fairGraham')}
        end={fair ? <View style={{ alignItems: 'flex-end' }}><Txt size={21} weight="display" align="end">{formatNumber(fair.value)}</Txt><Txt size={14} color="muted" align="end">{t(fair.gapPct > 0 ? 'fair.above' : 'fair.below', { n: gap })}</Txt></View> : <Txt color="muted">{t('common.notAvailable')}</Txt>}
      />
    );
  };
  return <View><Heading title={t('fair.title')} /><Group>{[row('peg'), row('graham')]}</Group><Hint text={t('fair.foot')} style={{ marginTop: 8 }} /></View>;
}
