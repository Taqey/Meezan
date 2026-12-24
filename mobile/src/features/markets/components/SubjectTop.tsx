import { View } from 'react-native';
import { Change } from '@/components/ui/Change';
import { Logo } from '@/components/ui/Logo';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';

/** Logo, name and price of a stock or a fund. */
export function SubjectTop({ logo, letter, code, name, by, price, change, priceNote }: { logo?: string; letter: string; code: string; name: string; by?: string; price?: number; change?: number; priceNote?: string }) {
  return (
    <View>
      <View style={{ flexDirection: 'row', alignItems: 'center', gap: 12, marginBottom: 8 }}>
        <Logo path={logo} name={letter} size={56} />
        <View style={{ flex: 1 }}><Txt weight="semibold" color="muted">{code}</Txt><Txt accessibilityRole="header" size={22} weight="display" line={1.35}>{name}</Txt>{by ? <Txt size={15} color="muted" line={1.4}>{by}</Txt> : null}</View>
      </View>
      <View style={{ flexDirection: 'row', alignItems: 'baseline', gap: 12 }}>{price === undefined ? <Txt size={56} weight="display" line={1.2}>—</Txt> : <RollingNumber value={price} size={56} price />}{change === undefined ? null : <Change value={change} size={17} />}</View>
      {priceNote ? <Txt size={15.5} color="muted">{priceNote}</Txt> : null}
    </View>
  );
}
