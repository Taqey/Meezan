import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Card } from '@/components/ui/Card';
import { Fact } from '@/components/ui/Fact';
import { Hint } from '@/components/ui/Hint';
import { Txt } from '@/components/ui/Txt';
import { useDates } from '@/lib/dates/useDates';
import { formatNumber } from '@/lib/format/formatNumber';
import { useLocale } from '@/providers/useLocale';
import { figureOf } from '../hooks/stockFigures';
import type { FigureKey } from '../hooks/stockFigures';
import { useFigureText } from '../hooks/useFigureText';
import { useMedians } from '../hooks/useMarket';

/** One tap explains a figure in plain words, with the middle of its sector beside it. */
export function FigureSheet({ stock, figure, onClose }: { stock: StockDetailDto; figure: FigureKey | null; onClose(): void }) {
  const { t, count } = useLocale();
  const dates = useDates();
  const text = useFigureText();
  const compared = figure === 'pe' || figure === 'peg' || figure === 'pb' ? figure : null;
  const medians = useMedians(stock.ticker, compared !== null).data;
  const key = figure ?? 'pe';
  const value = figureOf(stock, key);
  const median = compared ? medians?.[compared] : undefined;
  const dated = (key === 'earnings' || key === 'revenue') && stock.growthAsOf;
  return (
    <BottomSheet open={figure !== null} onClose={onClose} title={t(`figures.${key}`)}>
      <Txt size={key === 'cap' ? 38 : 52} weight="display" line={1.3}>{value === undefined ? '—' : text(key, value)}</Txt>
      <Txt style={{ marginTop: 4 }}>{value === undefined ? t('figures.missing') : t(`figures.${key}.what`, { n: value })}</Txt>
      <Txt style={{ marginTop: 8 }}>{t(`figures.${key}.how`)}{dated ? ` ${t('figures.asOf', { date: dates.full(dated) })}` : ''}</Txt>
      {median !== undefined && medians ? <Card style={{ paddingVertical: 4 }}><Fact first title={medians.sector} note={t('figures.median', { stocks: count('stock', medians.stocks) })} value={formatNumber(median)} /></Card> : null}
      <Hint text={t('figures.foot')} />
    </BottomSheet>
  );
}
