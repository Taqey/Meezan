import { useWindowDimensions, View } from 'react-native';
import { LEAN } from '@/lib/theme/LEAN';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** Progress through a set of questions. `breaks` opens a small gap before those places. */
export function Dots({ at, of, breaks = [] }: { at: number; of: number; breaks?: readonly number[] }) {
  const { c } = useTheme();
  const { t } = useLocale();
  // A long set on a small phone still leaves room for the action beside it.
  const tight = useWindowDimensions().width < 350 && of > 9;
  return (
    <View accessible accessibilityRole="progressbar" accessibilityLabel={t('common.stepOf', { at, of })} style={{ flexDirection: 'row', alignItems: 'center', gap: tight ? 3 : 6, minHeight: 24 }}>
      {Array.from({ length: of }, (_, i) => (
        <View key={i} style={{ width: i + 1 === at ? 26 : 8, height: 9, borderRadius: 2.5, transform: [{ skewX: LEAN }], backgroundColor: i + 1 <= at ? c.accent : c.dot, marginStart: breaks.includes(i) ? 8 : 0 }} />
      ))}
    </View>
  );
}
