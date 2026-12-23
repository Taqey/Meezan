import type { ReactNode } from 'react';
import { View } from 'react-native';
import { useLocale } from '@/providers/useLocale';
import { Icon } from './icons/Icon';
import { Ltr } from './Ltr';
import { Tap } from './Tap';
import { Txt } from './Txt';
import { useShort } from './useShort';

interface NumberPadProps {
  onKey(key: string): void;
  /** Last row, first place: "000", "00" or a custom key such as the fingerprint. */
  extra?: string | ReactNode;
}

export function NumberPad({ onKey, extra }: NumberPadProps) {
  const { t } = useLocale();
  const short = useShort();
  const cell = { width: '33.333%', minHeight: short ? 46 : 60, borderRadius: 20, alignItems: 'center', justifyContent: 'center' } as const;
  const key = (value: string) => (
    <Tap key={value} onPress={() => onKey(value)} scale={0.88} label={value} testID={`key-${value}`} style={cell}>
      <Txt size={short ? 24 : 27} weight="display" align="center" maxFontSizeMultiplier={1.1}>{value}</Txt>
    </Tap>
  );
  return (
    <Ltr style={{ flexDirection: 'row', flexWrap: 'wrap', width: '100%', marginBottom: 6 }}>
      {['1', '2', '3', '4', '5', '6', '7', '8', '9'].map(key)}
      {typeof extra === 'string' ? key(extra) : <View style={cell}>{extra}</View>}
      {key('0')}
      <Tap onPress={() => onKey('del')} scale={0.88} label={t('pad.delete')} testID="key-del" style={cell}><Icon name="delete" size={30} /></Tap>
    </Ltr>
  );
}
