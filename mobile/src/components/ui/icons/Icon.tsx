import { memo } from 'react';
import { View } from 'react-native';
import { SvgXml } from 'react-native-svg';
import type { Palette } from '@/lib/theme/palette';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { iconPaths } from './iconPaths';
import type { IconName } from './iconPaths';

interface IconProps {
  name: IconName;
  size?: number;
  color?: keyof Palette;
  stroke?: number;
  /** Arrows are drawn for Arabic and mirrored in English. */
  flip?: boolean;
}

export const Icon = memo(function Icon({ name, size = 24, color = 'text', stroke = 2, flip }: IconProps) {
  const { c } = useTheme();
  const { rtl } = useLocale();
  const xml = `<svg viewBox="0 0 24 24" fill="none" stroke="${c[color]}" stroke-width="${stroke}" stroke-linecap="round" stroke-linejoin="round">${iconPaths[name]}</svg>`;
  return (
    <View accessible={false} importantForAccessibility="no-hide-descendants" aria-hidden pointerEvents="none" style={flip && !rtl ? { transform: [{ scaleX: -1 }] } : undefined}>
      <SvgXml xml={xml} width={size} height={size} />
    </View>
  );
});
