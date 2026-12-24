import { useState } from 'react';
import { Txt } from '@/components/ui/Txt';

const ONE_LINE = 32;

/** A name is never cut: when it does not fit it gets one step smaller, then takes a second full line. */
export function ListName({ name }: { name: string }) {
  const [small, setSmall] = useState(false);
  return <Txt size={small ? 15.5 : 17} line={small ? 1.35 : 1.4} weight="semibold" maxFontSizeMultiplier={1.15} onLayout={(e) => { if (!small && e.nativeEvent.layout.height > ONE_LINE) setSmall(true); }}>{name}</Txt>;
}
