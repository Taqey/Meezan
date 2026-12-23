import { View } from 'react-native';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { Icon } from '../ui/icons/Icon';
import { Txt } from '../ui/Txt';

/** More or less than before, always with an arrow and the word. Under 3% it says "about the same". */
export function Compare({ now, before, name, size = 16, short }: { now: number; before: number; name: string; size?: number; short?: boolean }) {
  const { t } = useLocale();
  const money = useMoney();
  const gap = now - before;
  if (!before) return null;
  if (Math.abs(gap) / before < 0.03) return <Txt size={size} weight="semibold">{t('compare.same', { name })}</Txt>;
  const up = gap > 0;
  const color = up ? 'negative' : 'positive';
  const text = short ? t(up ? 'compare.moreThan' : 'compare.lessThan', { name }) : t(up ? 'compare.moreBy' : 'compare.lessBy', { amount: money(Math.abs(gap)), name });
  return <View style={{ flexDirection: 'row', alignItems: 'center', gap: 7 }}><Icon name={up ? 'up' : 'down'} size={15} stroke={3} color={color} /><Txt size={size} weight="semibold" color={color} style={{ flexShrink: 1 }}>{text}</Txt></View>;
}
