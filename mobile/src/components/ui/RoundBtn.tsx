import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { Tap } from './Tap';
import { Txt } from './Txt';

/** − and + beside a number. */
export function RoundBtn({ sign, onPress, size = 52 }: { sign: 'plus' | 'minus'; onPress(): void; size?: number }) {
  const { c } = useTheme();
  const { t } = useLocale();
  return (
    <Tap onPress={onPress} scale={0.88} label={t(sign === 'plus' ? 'common.increase' : 'common.decrease')} testID={sign} style={{ width: size, height: size, borderRadius: size, backgroundColor: c.field, alignItems: 'center', justifyContent: 'center' }}>
      <Txt size={size / 2} weight="display" align="center" line={1.2}>{sign === 'plus' ? '+' : '\u2212'}</Txt>
    </Tap>
  );
}
