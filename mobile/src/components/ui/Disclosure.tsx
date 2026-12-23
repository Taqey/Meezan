import { useState } from 'react';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { useTheme } from '@/providers/useTheme';
import { Enter } from './Enter';
import { Tap } from './Tap';
import { Txt } from './Txt';

/** A question that opens its answer in place. */
export function Disclosure({ title, children, style }: { title: string; children: ReactNode; style?: { marginTop?: number } }) {
  const { c } = useTheme();
  const [open, setOpen] = useState(false);
  return (
    <View style={[{ marginTop: 14, borderRadius: 18, backgroundColor: c.surface, overflow: 'hidden' }, style]}>
      <Tap onPress={() => setOpen(!open)} scale={0.99} label={title} state={{ expanded: open }} style={{ minHeight: 52, justifyContent: 'center', paddingHorizontal: 18, paddingVertical: 10 }}><Txt weight="semibold">{title}</Txt></Tap>
      {open ? <Enter from="above" distance={10}><View style={{ paddingHorizontal: 18, paddingBottom: 16, gap: 10 }}>{typeof children === 'string' ? <Txt line={1.6}>{children}</Txt> : children}</View></Enter> : null}
    </View>
  );
}
