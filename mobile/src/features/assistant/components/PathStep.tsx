import type { PathState } from '@meezan/core/contracts/assistant/PathState';
import { View } from 'react-native';
import { Bar } from '@/components/ui/Bar';
import { Icon } from '@/components/ui/icons/Icon';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import type { Palette } from '@/lib/theme/palette';
import { useTheme } from '@/providers/useTheme';

const LOOK: Record<PathState, [back: keyof Palette, front: keyof Palette]> = { done: ['accent', 'onAccent'], current: ['primary', 'onPrimary'], waiting: ['fieldFocus', 'text'], problem: ['red', 'onDanger'] };

interface PathStepProps {
  at: number;
  state: PathState;
  afterDone: boolean;
  title: string;
  note: string;
  percent?: number;
  onPress(): void;
  testID: string;
}

/** One station of the way, joined to the one before it. */
export function PathStep({ at, state, afterDone, title, note, percent, onPress, testID }: PathStepProps) {
  const { c } = useTheme();
  const [back, front] = LOOK[state];
  return (
    <View>
      {at > 1 ? <View style={{ position: 'absolute', start: 31, top: -16, height: 32, width: 3, backgroundColor: afterDone ? c.accent : c.track }} /> : null}
      <Tap onPress={onPress} scale={0.99} testID={testID} label={`${title}، ${note}`} style={{ flexDirection: 'row', alignItems: 'center', gap: 14, minHeight: 76, paddingHorizontal: 14, paddingVertical: 10, borderRadius: 20 }}>
        <View style={{ width: 36, height: 36, borderRadius: 36, alignItems: 'center', justifyContent: 'center', backgroundColor: c[back] }}>{state === 'done' ? <Icon name="check" size={20} stroke={3} color={front} /> : <Txt weight="display" line={1.2} color={front} align="center">{String(at)}</Txt>}</View>
        <View style={{ flex: 1 }}>
          <Txt size={18} weight="semibold">{title}</Txt><Txt size={15} color="muted">{note}</Txt>
          {percent === undefined ? null : <View style={{ maxWidth: 190, marginTop: 6 }}><Bar percent={percent} height={8} /></View>}
        </View>
        <Icon name="chevron" size={18} color="muted" flip />
      </Tap>
    </View>
  );
}
