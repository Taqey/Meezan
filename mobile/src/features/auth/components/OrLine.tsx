import { View } from 'react-native';
import { Txt } from '@/components/ui/Txt';
import { useTheme } from '@/providers/useTheme';

export function OrLine({ text }: { text: string }) {
  const { c } = useTheme();
  const line = <View style={{ flex: 1, height: 1, backgroundColor: c.line, opacity: 0.5 }} />;
  return <View style={{ flexDirection: 'row', alignItems: 'center', gap: 14, marginTop: 12 }}>{line}<Txt size={15} color="muted">{text}</Txt>{line}</View>;
}
