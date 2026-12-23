import Svg, { Path } from 'react-native-svg';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';

/** The two slanted bars. Used as the brand mark only. */
export function BrandMark({ width = 62, color = 'text' }: { width?: number; color?: keyof Palette }) {
  const { c } = useTheme();
  return (
    <Svg width={width} height={(width * 127) / 175} viewBox="0 0 175 127" aria-hidden>
      <Path fill={c[color]} d="M55 0H92V44L52 106H0V83Z" /><Path fill={c[color]} d="M123 21H175V44L120 127H83V83Z" />
    </Svg>
  );
}
