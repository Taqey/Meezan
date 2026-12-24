import type { ReactNode } from 'react';
import { View } from 'react-native';
import type { AccessibilityState } from 'react-native';
import type { Palette } from '@/lib/theme/palette';
import { Icon } from './icons/Icon';
import { Tap } from './Tap';
import { Txt } from './Txt';

interface RowProps {
  title: string;
  note?: string;
  value?: string;
  valueColor?: keyof Palette;
  valueWeight?: 'medium' | 'semibold';
  titleColor?: keyof Palette;
  icon?: ReactNode;
  end?: ReactNode;
  onPress?: () => void;
  disabled?: boolean;
  chevron?: boolean;
  tall?: boolean;
  role?: 'button' | 'switch';
  state?: AccessibilityState;
  testID?: string;
  children?: ReactNode;
}

/** One line of a group: what it is, its value, and where it leads. */
export function Row({ title, note, value, valueColor = 'muted', valueWeight = 'medium', titleColor = 'text', icon, end, onPress, disabled, chevron = true, tall, role, state, testID, children }: RowProps) {
  const body = (
    <View style={{ flexDirection: 'row', alignItems: 'center', gap: 12, minHeight: tall ? 70 : 58, paddingVertical: tall ? 10 : 8, paddingHorizontal: icon ? 14 : 18 }}>
      {icon}
      <View style={{ flex: 1, minWidth: 0 }}>
        <Txt size={tall ? 18 : 16.5} weight="semibold" line={1.4} color={disabled ? 'muted' : titleColor}>{title}</Txt>
        {note ? <Txt size={tall ? 15 : 14.5} color="muted" line={1.4}>{note}</Txt> : null}
        {children}
      </View>
      {value !== undefined ? <Txt size={tall ? 16 : 15} color={valueColor} weight={valueWeight} align="end" style={{ flexShrink: 0, maxWidth: icon ? '44%' : '55%' }}>{value}</Txt> : null}
      {end}
      {onPress && chevron && !disabled ? <Icon name="chevron" size={18} color="muted" flip /> : null}
    </View>
  );
  if (!onPress) return body;
  return <Tap onPress={onPress} disabled={disabled} scale={0.99} role={role} state={state} testID={testID} label={[title, note, value].filter(Boolean).join('، ')}>{body}</Tap>;
}
