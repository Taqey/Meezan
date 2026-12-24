import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import { useWindowDimensions, View } from 'react-native';
import type { TextKey } from '@/lib/i18n/types';
import { LEAN } from '@/lib/theme/LEAN';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Tap } from '../ui/Tap';
import { Txt } from '../ui/Txt';

interface RangePickerProps {
  value: ChartRange;
  ranges: readonly ChartRange[];
  available: readonly ChartRange[];
  onChange(range: ChartRange): void;
}

/** All the ranges in one row, each as wide as its word needs; a range without enough data is off. */
export function RangePicker({ value, ranges, available, onChange }: RangePickerProps) {
  const screen = useWindowDimensions().width;
  const [size, side] = screen < 350 ? [12.5, 2] : screen < 385 ? [13.5, 4] : [14.5, 5];
  const { c } = useTheme();
  const { t } = useLocale();
  return (
    <View accessibilityRole="radiogroup" accessibilityLabel={t('range.label')} style={{ flexDirection: 'row', marginTop: 12, marginHorizontal: -6 }}>
      {ranges.map((range) => {
        const on = range === value;
        const off = !available.includes(range);
        return (
          <Tap key={range} onPress={() => onChange(range)} disabled={off} role="radio" state={{ checked: on }} label={t(`range.${range}` as TextKey)} testID={`range-${range}`} style={{ flexGrow: 1, minHeight: 44, paddingHorizontal: side, alignItems: 'center', justifyContent: 'center', opacity: off ? 0.38 : 1 }}>
            {on ? <View style={{ position: 'absolute', top: 4, bottom: 4, start: 2, end: 2, borderRadius: 10, transform: [{ skewX: LEAN }], backgroundColor: c.cardSegment }} /> : null}
            <Txt size={size} numberOfLines={1} weight="semibold" align="center" color="text" maxFontSizeMultiplier={1}>{t(`range.${range}.short` as TextKey)}</Txt>
          </Tap>
        );
      })}
    </View>
  );
}
