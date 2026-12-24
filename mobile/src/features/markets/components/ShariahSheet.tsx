import type { ShariahReportDto } from '@meezan/core/contracts/market/ShariahReportDto';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Card } from '@/components/ui/Card';
import { Fact } from '@/components/ui/Fact';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Load } from '@/components/ui/Load';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { ar } from '@/lib/i18n/ar';
import { isolate } from '@/lib/i18n/isolate';
import type { TextKey } from '@/lib/i18n/types';
import type { Palette } from '@/lib/theme/palette';
import { useLocale } from '@/providers/useLocale';
import { useShariah } from '../hooks/useMarket';

export function ShariahSheet({ ticker, open, onClose }: { ticker: string; open: boolean; onClose(): void }) {
  const { t } = useLocale();
  const report = useShariah(ticker, open);
  return <BottomSheet open={open} onClose={onClose} title={t('stock.shariah')} tall><Load query={report}>{(r) => <Report report={r} />}</Load></BottomSheet>;
}

const tone = (state: string): keyof Palette => (state === 'compliant' || state === 'pass' ? 'positive' : state === 'nonCompliant' || state === 'fail' ? 'negative' : 'muted');

/** Verdict, who gave it, the numbers behind it, the six standards and what each source says. */
function Report({ report: r }: { report: ShariahReportDto }) {
  const { t } = useLocale();
  if (r.hasBoard) return <View><Txt size={32} weight="display" color="positive">{t('shariah.compliant')}</Txt><Txt>{t('shariah.board')}</Txt></View>;
  const percent = (v: number) => isolate(formatPercent(v));
  const passed = r.standards.filter((s) => s.result === 'pass').length;
  const reason = r.activityOk === false ? t('shariah.activityBad') : r.standards.length ? t('shariah.passed', { n: passed, of: r.standards.length }) : t('shariah.noRatios');
  const standard = (key: string) => (`shariah.standard.${key}` in ar ? t(`shariah.standard.${key}` as TextKey) : key);
  const card = { marginTop: 0, paddingVertical: 4 };
  return (
    <View>
      <Txt size={32} weight="display" color={r.state === 'unknown' ? 'text' : tone(r.state)}>{t(`shariah.${r.state}`)}</Txt>
      <Txt>{reason}</Txt>
      {r.state === 'compliant' && r.decidedBy.length ? <Txt weight="semibold" style={{ marginTop: 4 }}>{t('shariah.by', { names: r.decidedBy.join('، ') })}</Txt> : r.state === 'unknown' ? <Hint text={t('shariah.nobody')} style={{ marginTop: 4 }} /> : null}
      <Heading title={t('shariah.numbers')} />
      <Card style={card}>
        <Fact first title={t('shariah.income')} note={t('shariah.incomeNote')} value={r.prohibitedIncome === undefined ? t('shariah.na') : percent(r.prohibitedIncome)} />
        <Fact title={t('shariah.debt')} note={t('shariah.debtNote')} value={r.interestDebt === undefined ? t('shariah.na') : percent(r.interestDebt)} />
      </Card>
      {r.standards.length ? <Heading title={t('shariah.standards')} /> : null}
      {r.standards.length ? <Card style={card}>{r.standards.map((s, i) => <Fact key={s.key} first={!i} title={standard(s.key)} note={[s.maxIncome === undefined ? '' : t('shariah.limitIncome', { n: percent(s.maxIncome) }), s.maxDebt === undefined ? '' : t('shariah.limitDebt', { n: percent(s.maxDebt) })].filter(Boolean).join('، ')} value={t(`shariah.${s.result}`)} color={tone(s.result)} />)}</Card> : null}
      {r.opinions.length ? <Heading title={t('shariah.opinions')} /> : null}
      {r.opinions.length ? <Card style={card}>{r.opinions.map((o, i) => <Fact key={o.source} first={!i} title={o.source} note={o.note} value={t(o.state === 'unknown' ? 'shariah.na' : `shariah.${o.state}`)} color={tone(o.state)} />)}</Card> : null}
      <Hint text={t('shariah.foot')} />
    </View>
  );
}
