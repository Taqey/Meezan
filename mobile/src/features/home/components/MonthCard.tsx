import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import { router } from 'expo-router';
import { View } from 'react-native';
import { Card } from '@/components/ui/Card';
import { Icon } from '@/components/ui/icons/Icon';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { LimitBar } from './LimitBar';

const share = (part: number, whole: number) => (whole > 0 ? (part / whole) * 100 : part > 0 ? 100 : 0);

/** What was really spent, as a share of the money that came. The extras limit is said only once it is passed. */
export function MonthCard({ home, essentialsSpent, extrasSpent, onWhy }: { home: HomeDto; essentialsSpent: number; extrasSpent: number; onWhy(): void }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const { income, extrasLimit } = home.limits;
  // Without income there is nothing to measure against yet.
  const over = income > 0 ? extrasSpent - extrasLimit : 0;
  return (
    <Card style={{ marginTop: 0, paddingHorizontal: 18, paddingTop: 14, paddingBottom: 8 }}>
      <Txt accessibilityRole="header" size={18} weight="display">{t('home.month')}</Txt>
      <LimitBar at={0} title={t('home.essentials')} value={t('home.essentials.value', { amount: money(essentialsSpent) })} percent={share(essentialsSpent, income)} onPress={onWhy} />
      <LimitBar at={1} title={t('home.extras')} value={over > 0 ? t('home.extras.over', { amount: money(extrasSpent), over: money(over) }) : t('home.essentials.value', { amount: money(extrasSpent) })} percent={share(extrasSpent, income)} bad={over > 0} onPress={onWhy} />
      <Tap onPress={() => router.push('/commitments')} scale={0.99} label={`${t('home.reservedRow')}: ${money(home.reserved)}`} testID="reserved" style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', minHeight: 48, borderTopWidth: 1, borderTopColor: c.separator }}>
        <Txt weight="semibold">{t('home.reservedRow')}</Txt>
        <View style={{ flexDirection: 'row', alignItems: 'center', gap: 8 }}><Txt weight="semibold">{money(home.reserved)}</Txt><Icon name="chevron" size={18} color="muted" flip /></View>
      </Tap>
    </Card>
  );
}
