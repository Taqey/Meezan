import { router } from 'expo-router';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Heading } from '@/components/ui/Heading';
import { Steps } from '@/components/ui/Steps';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

/** The user picks the stocks; the app only says how much goes there. */
export function OwnStocks({ amount }: { amount: number }) {
  const { t } = useLocale();
  const money = useMoney();
  return (
    <View>
      <Heading title={t('plan.stocksTitle')} />
      <Steps items={[t('plan.stocks.1'), t('plan.stocks.2'), t('plan.stocks.3', { amount: money(amount) })]} />
      <Btn title={t('plan.openStocks')} style={{ marginTop: 16 }} onPress={() => router.push('/markets/stocks/list')} />
      <Btn kind="second" title={t('plan.simplifier')} style={{ marginTop: 10 }} onPress={() => router.push({ pathname: '/simplifier', params: { amount } })} />
    </View>
  );
}
