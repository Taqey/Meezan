import { useState } from 'react';
import { View } from 'react-native';
import { formatNumber } from '@/lib/format/formatNumber';
import { Ltr } from './Ltr';
import { NumberPad } from './NumberPad';
import { QuickAmounts } from './QuickAmounts';
import { Txt } from './Txt';
import { typeWeight } from './typeWeight';
import { useShort } from './useShort';

interface WeightPadProps {
  value: number;
  onChange(value: number): void;
  unit: string;
  quick?: readonly number[];
}

/** A weight with its fraction, on the same pad as money. */
export function WeightPad({ value, onChange, unit, quick }: WeightPadProps) {
  const short = useShort();
  const [{ text, fresh }, setTyped] = useState({ text: value ? String(value) : '', fresh: true });
  const set = (next: string, isFresh = false) => { setTyped({ text: next, fresh: isFresh }); onChange(Number(next) || 0); };
  const [whole = '', part] = text.split('.');
  const shown = `${formatNumber(Number(whole || 0))}${part === undefined ? '' : `.${part}`}`;
  return (
    <>
      <View accessible accessibilityLiveRegion="polite" accessibilityLabel={`${shown} ${unit}`} testID="weight" style={{ flexGrow: 1, minHeight: short ? 84 : 112, alignItems: 'center', justifyContent: 'center' }}>
        <Ltr style={{ opacity: Number(text) ? 1 : 0.55 }}><Txt size={short ? 54 : 70} weight="display" line={1.2} align="center" maxFontSizeMultiplier={1}>{shown}</Txt></Ltr>
        <Txt align="center">{unit}</Txt>
      </View>
      {quick ? <QuickAmounts amounts={quick} onPick={(v) => set(String(v), true)} /> : null}
      <NumberPad extra="." onKey={(key) => set(typeWeight(text, key, fresh))} />
    </>
  );
}
