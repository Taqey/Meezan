import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Txt } from '@/components/ui/Txt';

/** An empty result always offers a way on. */
export function NothingFound({ title, ways }: { title: string; ways: readonly { title: string; onPress(): void }[] }) {
  return <View style={{ gap: 10, paddingVertical: 18 }}><Txt size={18} weight="semibold">{title}</Txt>{ways.map((w) => <Btn key={w.title} kind="second" title={w.title} onPress={w.onPress} />)}</View>;
}
