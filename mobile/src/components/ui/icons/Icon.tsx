import { memo } from 'react';
import { View } from 'react-native';
import { parse, SvgAst } from 'react-native-svg';
import type { JsxAST } from 'react-native-svg';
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

const drawings = new Map<IconName, JsxAST | null>();

/** Reading the drawing is the slow part, so each one is read once and only its colour and size change. */
function drawingOf(name: IconName): JsxAST | null {
  let drawing = drawings.get(name);
  if (drawing === undefined) {
    drawing = parse(`<svg viewBox="0 0 24 24" fill="none" stroke-linecap="round" stroke-linejoin="round">${iconPaths[name]}</svg>`);
    drawings.set(name, drawing);
  }
  return drawing;
}

export const Icon = memo(function Icon({ name, size = 24, color = 'text', stroke = 2, flip }: IconProps) {
  const { c } = useTheme();
  const { rtl } = useLocale();
  return (
    <View accessible={false} importantForAccessibility="no-hide-descendants" aria-hidden pointerEvents="none" style={flip && !rtl ? { transform: [{ scaleX: -1 }] } : undefined}>
      <SvgAst ast={drawingOf(name)} override={{ width: size, height: size, stroke: c[color], strokeWidth: stroke }} />
    </View>
  );
});
