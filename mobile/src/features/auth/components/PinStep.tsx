import type { ReactNode } from 'react';
import { View } from 'react-native';
import { Header } from '@/components/ui/Header';
import { NumberPad } from '@/components/ui/NumberPad';
import { PinDots } from '@/components/ui/PinDots';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { usePinEntry } from '../hooks/usePinEntry';

interface PinStepProps {
  title: string;
  note?: string;
  onBack?: () => void;
  end?: ReactNode;
  /** Null accepts the PIN; a text is shown as the reason it was refused. */
  check(pin: string): Promise<string | null>;
  extraKey?: ReactNode;
  footer?: ReactNode;
  top?: ReactNode;
}

export function PinStep({ title, note, onBack, end, check, extraKey, footer, top }: PinStepProps) {
  const entry = usePinEntry(check);
  return (
    <Screen header={onBack || end ? <Header onBack={onBack} end={end} /> : null} footer={<><NumberPad onKey={entry.press} extra={extraKey} />{footer}</>}>
      <View>{top}</View>
      <Title title={title} note={note} />
      <PinDots count={entry.count} good={entry.good} shakes={entry.shakes} />
      <Txt accessibilityRole="alert" accessibilityLiveRegion="polite" size={15.5} weight="semibold" color="negative" align="center" style={{ marginTop: 10, minHeight: 24 }}>{entry.error}</Txt>
    </Screen>
  );
}
