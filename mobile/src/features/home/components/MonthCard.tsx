import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import { Card } from '@/components/ui/Card';
import { Txt } from '@/components/ui/Txt';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { LimitBar } from './LimitBar';

const share = (part: number, whole: number) => (whole > 0 ? (part / whole) * 100 : part > 0 ? 100 : 0);

/** What was really spent, as a share of the money that came. The extras limit is said only once it is passed. */
export function MonthCard({ home, essentialsSpent, extrasSpent, onWhy }: { home: HomeDto; essentialsSpent: number; extrasSpent: number; onWhy(): void }) {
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
    </Card>
  );
}
