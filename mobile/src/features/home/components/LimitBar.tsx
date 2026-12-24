import { View } from 'react-native';
import { Bar } from '@/components/ui/Bar';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';

/** What one side of the spending took of the month's money. */
export function LimitBar({ title, value, percent, bad, at, onPress }: { title: string; value: string; percent: number; bad?: boolean; at: number; onPress(): void }) {
  return (
    <Tap onPress={onPress} scale={0.99} label={`${title}: ${value}`} style={{ paddingTop: 10, paddingBottom: 12 }}>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', justifyContent: 'space-between', alignItems: 'baseline', columnGap: 10, marginBottom: 8 }}>
        <Txt weight="semibold">{title}</Txt><Txt size={15.5} weight={bad ? 'semibold' : 'medium'} color={bad ? 'negative' : 'muted'}>{value}</Txt>
      </View>
      <Bar percent={percent} color={bad ? 'red' : 'accent'} track="cardSegment" at={at} />
    </Tap>
  );
}
