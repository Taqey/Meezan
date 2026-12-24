import { useState } from 'react';
import { View } from 'react-native';
import { ChoiceBox } from './ChoiceBox';
import { IconTile } from './icons/IconTile';
import type { IconKind } from './icons/iconKinds';
import { Txt } from './Txt';

/** Kinds of things as tiles, each with its own icon and hue. */
export function TileGrid<T extends string>({ items, onPick }: { items: readonly { key: T; title: string; icon: IconKind }[]; onPick(key: T): void }) {
  const [on, setOn] = useState<T | null>(null);
  return (
    <View accessibilityRole="radiogroup" style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 10, marginTop: 14 }}>
      {items.map((x) => (
        <ChoiceBox key={x.key} testID={`tile-${x.key}`} on={on === x.key} label={x.title} onPress={() => { setOn(x.key); setTimeout(() => { onPick(x.key); setOn(null); }, 240); }} style={{ width: '48.4%', minHeight: 104, paddingHorizontal: 14, paddingVertical: 14, justifyContent: 'flex-start' }}>
          <View style={{ gap: 8, alignItems: 'flex-start' }}><IconTile kind={x.icon} /><Txt size={18} weight="display" line={1.3} color={on === x.key ? 'onAccent' : 'text'}>{x.title}</Txt></View>
        </ChoiceBox>
      ))}
    </View>
  );
}
