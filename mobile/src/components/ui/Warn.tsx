import { View } from 'react-native';
import { useTheme } from '@/providers/useTheme';
import { Txt } from './Txt';

export function Warn({ title, text }: { title: string; text?: string }) {
  const { c } = useTheme();
  return (
    <View accessible accessibilityRole="alert" style={{ borderRadius: 22, backgroundColor: c.warnSurface, paddingHorizontal: 18, paddingVertical: 14, marginTop: 14 }}>
      <Txt size={18} weight="semibold">{title}</Txt>
      {text ? <Txt style={{ marginTop: 2 }}>{text}</Txt> : null}
    </View>
  );
}
