import { View } from 'react-native';
import type { StyleProp, ViewStyle } from 'react-native';
import type { Palette } from '@/lib/theme/palette';
import { ChoiceBox } from './ChoiceBox';
import { Txt } from './Txt';

interface ChipProps {
  title: string;
  extra?: string;
  on?: boolean;
  onPress(): void;
  fill?: keyof Palette;
  surface?: keyof Palette;
  textColor?: keyof Palette;
  onColor?: keyof Palette;
  many?: boolean;
  disabled?: boolean;
  label?: string;
  style?: StyleProp<ViewStyle>;
  size?: number;
  testID?: string;
  /** Shares a row of equal places, where larger text would be cut. */
  tight?: boolean;
}

export function Chip({ title, extra, on = false, onPress, fill = 'primary', surface, textColor = 'text', onColor = 'onPrimary', many, disabled, label, style, size = 16, testID, tight }: ChipProps) {
  const color = on ? onColor : textColor;
  return (
    <ChoiceBox on={on} onPress={onPress} fill={fill} surface={surface} many={many} testID={testID} disabled={disabled} label={label ?? (extra ? `${title} ${extra}` : title)} style={[{ minHeight: 46, borderRadius: 99, paddingHorizontal: 16 }, style]}>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'center', gap: 8 }}>
        <Txt size={size} weight="semibold" color={color} maxFontSizeMultiplier={tight ? 1.05 : 1.3}>{title}</Txt>
        {extra ? <Txt size={14.5} color={color} style={{ opacity: 0.8 }}>{extra}</Txt> : null}
      </View>
    </ChoiceBox>
  );
}
