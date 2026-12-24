import type { FundLimitDto } from '@meezan/core/contracts/market/FundLimitDto';
import { fundMix } from '@meezan/core/funds/fundMix';
import type { FundPart } from '@meezan/core/funds/FundSpread';
import { useMemo, useState } from 'react';
import { View } from 'react-native';
import Animated, { useReducedMotion } from 'react-native-reanimated';
import { Card } from '@/components/ui/Card';
import { Heading } from '@/components/ui/Heading';
import { Hint } from '@/components/ui/Hint';
import { Segmented } from '@/components/ui/Segmented';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import type { Palette } from '@/lib/theme/palette';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** A colour stays with its kind when the case changes. No green or red: those mean up and down. */
const COLOURS: readonly (keyof Palette)[] = ['pie1', 'pie2', 'pie3', 'pie4', 'hue4', 'pie5', 'hue2', 'hue1', 'pie6'];
const colourOf = (at: number) => COLOURS[at % COLOURS.length] ?? 'pie6';
const MARKS = [0, 25, 50, 75, 100];

/** The number line: how the prospectus lets the fund spread its money, on a usual day and when the market is rough. */
export function FundLimits({ limits }: { limits: readonly FundLimitDto[] }) {
  const { t } = useLocale();
  const { c } = useTheme();
  const still = useReducedMotion();
  const [rough, setRough] = useState(false);
  const mix = useMemo(() => fundMix(limits), [limits]);
  if (!mix) return null;
  const parts = (rough && mix.rough) || mix.usual;
  const share = (at: number) => parts.find((p) => p.at === at)?.percent ?? 0;
  const percent = (v: number) => isolate(formatPercent(v));
  const allowed = ({ min, max }: FundLimitDto) => (min > 0 && max < 100 ? t('fund.limit.between', { min: percent(min), max: percent(max) }) : min > 0 ? t('fund.limit.least', { n: percent(min) }) : t('fund.limit.most', { n: percent(max) }));
  const spoken = parts.filter((p) => p.percent > 0).map((p) => `${p.limits.map((x) => x.name).join(' + ')} ${percent(p.percent)}`).join('، ');
  return (
    <View testID="fund-limits">
      <Heading title={t('fund.limits')} />
      <Card style={{ marginTop: 0, paddingVertical: 16 }}>
        {mix.rough ? <Segmented label={t('fund.limits')} value={rough ? 'rough' : 'usual'} onChange={(key: 'usual' | 'rough') => setRough(key === 'rough')} options={[{ key: 'usual', title: t('fund.limits.usual') }, { key: 'rough', title: t('fund.limits.rough') }]} style={{ marginBottom: 18, backgroundColor: c.cardSegment }} /> : null}
        <View accessible accessibilityRole="image" accessibilityLabel={spoken}>
          <View style={{ flexDirection: 'row', height: 22, borderRadius: 8, overflow: 'hidden', backgroundColor: c.track }}>
            {limits.map((limit, at) => <Animated.View key={limit.name} style={{ width: `${share(at)}%`, height: 22, backgroundColor: c[colourOf(at)], borderEndWidth: share(at) > 0 && share(at) < 100 ? 2 : 0, borderEndColor: c.surface, transitionProperty: 'width', transitionDuration: still ? 0 : 380 }} />)}
          </View>
          <View style={{ height: 24, marginTop: 5, flexDirection: 'row', justifyContent: 'space-between' }}>{MARKS.map((n) => <Txt key={n} size={13} color="muted">{percent(n)}</Txt>)}</View>
        </View>
        <View style={{ marginTop: 6 }}>{parts.map((part, i) => <Part key={part.at} part={part} first={!i} percent={percent(part.percent)} allowed={allowed} />)}</View>
        <Hint text={t('fund.limits.note')} />
      </Card>
    </View>
  );
}

function Part({ part, first, percent, allowed }: { part: FundPart; first: boolean; percent: string; allowed(limit: FundLimitDto): string }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const single = part.limits.length === 1;
  return (
    <View accessible style={{ flexDirection: 'row', gap: 10, paddingVertical: 10, borderTopWidth: first ? 0 : 1, borderTopColor: c.separator }}>
      <View style={{ width: 12, height: 12, borderRadius: 4, marginTop: 7, backgroundColor: c[colourOf(part.at)] }} />
      <View style={{ flex: 1, minWidth: 0, gap: single ? 0 : 6 }}>
        {single ? null : <Txt size={14.5} color="muted" line={1.45}>{t('fund.limits.joined')}</Txt>}
        {part.limits.map((limit) => (
          <View key={limit.name}>
            <Txt size={16} weight="semibold" line={1.4}>{limit.name}</Txt>
            <Txt size={14.5} color="muted" line={1.45}>{[allowed(limit), limit.note].filter(Boolean).join('. ')}</Txt>
          </View>
        ))}
      </View>
      <Txt size={18} weight="display" align="end">{percent}</Txt>
    </View>
  );
}
