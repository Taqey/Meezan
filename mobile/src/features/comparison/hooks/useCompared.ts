import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import { formatNumber } from '@/lib/format/formatNumber';
import { formatPercent } from '@/lib/format/formatPercent';
import { useBigMoney } from '@/lib/format/useBigMoney';
import { isolate } from '@/lib/i18n/isolate';
import type { Subject, SubjectKind } from '@/lib/market/Subject';
import { useSubjectFund, useSubjectStock } from '@/lib/market/useSubjects';
import { useLocale } from '@/providers/useLocale';

export interface CompareRow {
  title: string;
  values: readonly [string, string];
}

/** Both sides and their figures as text. A figure neither side has is left out. */
export function useCompared(kind: SubjectKind, [a, b]: readonly [string | undefined, string | undefined]) {
  const { t } = useLocale();
  const big = useBigMoney();
  const code = (of: SubjectKind, value?: string) => (kind === of ? value : undefined);
  const stocks = [useSubjectStock(code('stock', a)), useSubjectStock(code('stock', b))] as const;
  const funds = [useSubjectFund(code('fund', a)), useSubjectFund(code('fund', b))] as const;
  const none = t('common.notAvailable');
  const number = (v?: number) => (v === undefined ? undefined : isolate(formatNumber(v)));
  const percent = (v?: number, sign = false) => (v === undefined ? undefined : isolate(formatPercent(v, { sign })));
  const rowsOf = <T,>(x: T, y: T, figures: readonly (readonly [string, (item: T) => string | undefined])[]): CompareRow[] =>
    figures.map(([title, read]) => ({ title, both: [read(x), read(y)] as const })).filter(({ both }) => both[0] !== undefined || both[1] !== undefined).map(({ title, both }) => ({ title, values: [both[0] ?? none, both[1] ?? none] }));

  const gap = (s: StockDetailDto) => { const f = s.fair[0]; return f && `${t(f.gapPct > 0 ? 'fair.above' : 'fair.below', { n: isolate(formatPercent(Math.abs(f.gapPct))) })}\n${t(f.method === 'peg' ? 'fair.byPeg' : 'fair.byGraham')}`; };
  const stockFigures: [string, (s: StockDetailDto) => string | undefined][] = [
    [t('compare.price'), (s) => number(s.price)], [t('stock.today'), (s) => percent(s.changePct, true)], [t('stock.shariah'), (s) => t(`shariah.${s.shariah}`)], [t('stock.sector'), (s) => s.sector],
    [`${t('figures.pe')} P/E`, (s) => number(s.pe)], [`${t('figures.peg')} PEG`, (s) => number(s.peg)], [`${t('figures.pb')} P/B`, (s) => number(s.pb)], [t('figures.eps'), (s) => number(s.eps)],
    [t('figures.earnings'), (s) => percent(s.earningsGrowth, true)], [t('figures.revenue'), (s) => percent(s.revenueGrowth, true)], [t('figures.cap'), (s) => (s.marketCap === undefined ? undefined : big(s.marketCap))], [t('fair.title'), gap],
  ];
  const fundFigures: [string, (f: FundDetailDto) => string | undefined][] = [
    [t('compare.kind'), (f) => f.category], [t('fund.return1Y'), (f) => percent(f.return1Y, true)], [t('fund.return3Y'), (f) => percent(f.return3Y, true)], [t('fund.risk'), (f) => (f.risk ? t(`fund.risk.${f.risk}`) : undefined)],
    [t('fund.drawdown'), (f) => percent(f.maxDrawdown)], [t('fund.volatility'), (f) => percent(f.volatility)], [t('fund.fee'), (f) => (f.fee ? percent(f.fee) : undefined)], [t('fund.minimum'), (f) => f.minimum],
    [t('fund.size'), (f) => (f.size ? big(f.size) : undefined)], [t('compare.currency'), (f) => f.currency], [t('fund.shariah'), (f) => t(f.isShariah ? 'shariah.compliant' : 'shariah.fund.no')], [t('fund.since'), (f) => (f.startYear ? String(f.startYear) : undefined)],
  ];
  const queries = kind === 'stock' ? stocks : funds;
  const subject = (i: 0 | 1): Subject | undefined => { const s = stocks[i].data; const f = funds[i].data; return s ? { kind: 'stock', code: s.ticker, name: s.name, logo: s.logo } : f ? { kind: 'fund', code: f.code, name: f.name, logo: f.logo } : undefined; };
  const rows = kind === 'stock' ? stocks[0].data && stocks[1].data && rowsOf(stocks[0].data, stocks[1].data, stockFigures) : funds[0].data && funds[1].data && rowsOf(funds[0].data, funds[1].data, fundFigures);
  return { subjects: [subject(0), subject(1)] as const, rows: rows ?? null, failed: queries.find((q) => q.isError && !q.data)?.error, retry: () => queries.forEach((q) => { if (q.isError) void q.refetch(); }) };
}
