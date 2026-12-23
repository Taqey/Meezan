import { View } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { Txt } from './Txt';
import { useShort } from './useShort';

interface TitleProps {
  title: string;
  note?: string;
  /** A small line above: what this question belongs to. */
  context?: string;
  size?: number;
  center?: boolean;
}

export function Title({ title, note, context, size, center }: TitleProps) {
  const { rtl } = useLocale();
  const short = useShort();
  const align = center ? 'center' : 'start';
  return (
    <View>
      {context ? <Txt weight="semibold" color="muted" align={align} style={{ marginTop: 10 }}>{context}</Txt> : null}
      <Txt accessibilityRole="header" size={size ?? (short ? (rtl ? 28 : 25) : rtl ? 34 : 32)} weight="display" line={1.35} align={align}>{title}</Txt>
      {note ? <Txt size={short ? 16 : 18} align={align} line={1.55} style={{ marginTop: 6 }}>{note}</Txt> : null}
    </View>
  );
}
