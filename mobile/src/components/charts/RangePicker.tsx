import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import { useWindowDimensions, View } from 'react-native';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Tap } from '../ui/Tap';
import { Txt } from '../ui/Txt';

const RANGES: readonly ChartRange[] = ['day', 'week', 'month', 'sixMonths', 'thisYear', 'year', 'threeYears', 'fiveYears'];

/** Eight ranges in two rows; a range without enough data is off. */
export function RangePicker({ value, available, onChange }: { value: ChartRange; available: readonly ChartRange[]; onChange(range: ChartRange): void }) {
  const narrow = useWindowDimensions().width < 350;
  const { c } = useTheme();
  const { t } = useLocale();
  return (
    <View accessibilityRole="radiogroup" accessibilityLabel={t('range.label')} style={{ flexDirection: 'row', flexWrap: 'wrap', marginTop: 12, marginHorizontal: -3 }}>
      {RANGES.map((range) => {
        const on = range === value;
        const off = !available.includes(range);
        return (
          <View key={range} style={{ width: '25%', padding: narrow ? 1 : 3 }}>
            <Tap onPress={() => onChange(range)} disabled={off} role="radio" state={{ checked: on }} label={t(`range.${range}` as TextKey)} testID={`range-${range}`} style={{ minHeight: 44, borderRadius: 99, alignItems: 'center', justifyContent: 'center', backgroundColor: on ? c.primary : 'transparent', opacity: off ? 0.38 : 1 }}>
              <Txt size={narrow ? 13.5 : 15} numberOfLines={1} weight="semibold" align="center" color={on ? 'onPrimary' : 'text'} maxFontSizeMultiplier={1.1}>{t(`range.${range}` as TextKey)}</Txt>
            </Tap>
          </View>
        );
      })}
    </View>
  );
}
