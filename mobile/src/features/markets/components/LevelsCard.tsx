import type { LevelsDto } from '@meezan/core/contracts/market/LevelsDto';
import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { Ltr } from '@/components/ui/Ltr';
import { Txt } from '@/components/ui/Txt';
import { formatNumber } from '@/lib/format/formatNumber';
import { useLocale } from '@/providers/useLocale';

const ORDER = [['s2', 'negative'], ['s1', 'negative'], ['pivot', 'text'], ['r1', 'positive'], ['r2', 'positive']] as const;

export function LevelsCard({ levels }: { levels: LevelsDto }) {
  const { t } = useLocale();
  return (
    <Card style={{ paddingVertical: 14 }}>
      <Txt size={16} weight="semibold" color="muted">{t('levels.title')}</Txt>
      <Ltr style={{ flexDirection: 'row', marginTop: 10 }}>{ORDER.map(([key, color]) => <View key={key} accessible accessibilityLabel={`${t(`levels.${key}`)}: ${levels[key]}`} style={{ flex: 1, alignItems: 'center' }}><Txt size={15.5} weight="semibold" color={color} align="center" maxFontSizeMultiplier={1.1}>{formatNumber(levels[key])}</Txt><Txt size={13} color="muted" align="center" maxFontSizeMultiplier={1}>{t(`levels.${key}`)}</Txt></View>)}</Ltr>
    </Card>
  );
}
