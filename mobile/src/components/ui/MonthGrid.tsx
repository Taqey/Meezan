import { View } from 'react-native';
import { useMonthName } from '@/lib/dates/useMonthName';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Chip } from './Chip';
import { Icon } from './icons/Icon';
import { Tap } from './Tap';
import { Txt } from './Txt';

/** Picks a month: twelve months and a year stepper. `value` is a month index. */
export function MonthGrid({ value, onChange }: { value: number; onChange(value: number): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const month = useMonthName();
  const year = Math.floor(value / 12);
  const step = (by: 1 | -1) => (
    <Tap onPress={() => onChange(value + 12 * by)} disabled={by < 0 ? year <= 2018 : year >= 2045} label={t(by < 0 ? 'month.yearBefore' : 'month.yearAfter')} style={{ width: 52, height: 52, borderRadius: 26, backgroundColor: c.field, alignItems: 'center', justifyContent: 'center' }}>
      <Icon name={by < 0 ? 'back' : 'chevron'} size={24} flip />
    </Tap>
  );
  return (
    <View style={{ marginTop: 18 }}>
      <View style={{ flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 12 }}>
        {step(-1)}<Txt size={30} weight="display">{String(year)}</Txt>{step(1)}
      </View>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 10 }}>
        {Array.from({ length: 12 }, (_, i) => <Chip key={i} title={month(i)} size={17} on={i === value % 12} onPress={() => onChange(year * 12 + i)} style={{ minHeight: 56, borderRadius: 18, paddingHorizontal: 4, flexBasis: '30%', flexGrow: 1 }} />)}
      </View>
    </View>
  );
}
