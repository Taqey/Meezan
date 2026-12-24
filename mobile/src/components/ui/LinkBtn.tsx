import type { StyleProp, ViewStyle } from 'react-native';
import type { Palette } from '@/lib/theme/palette';
import { Tap } from './Tap';
import { Txt } from './Txt';

interface LinkBtnProps {
  title: string;
  onPress(): void;
  size?: number;
  color?: keyof Palette;
  style?: StyleProp<ViewStyle>;
  disabled?: boolean;
  testID?: string;
}

/** An underlined text action. */
export function LinkBtn({ title, onPress, size = 17, color = 'text', style, disabled, testID }: LinkBtnProps) {
  return (
    <Tap onPress={onPress} ripple={false} label={title} disabled={disabled} testID={testID} style={[{ minHeight: 44, minWidth: 44, paddingHorizontal: 6, justifyContent: 'center', opacity: disabled ? 0.45 : 1 }, style]}>
      <Txt size={size} line={1.35} weight="semibold" color={color} underline align="center">{title}</Txt>
    </Tap>
  );
}
