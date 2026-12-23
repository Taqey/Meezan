import { router } from 'expo-router';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Txt } from '@/components/ui/Txt';
import { useAddMoney } from '@/lib/money/addMoneyStore';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

/** Asked only in the payday window; "not yet" keeps quiet until the next month. */
export function PaydayCard({ onNotYet }: { onNotYet(): void }) {
  const { t } = useLocale();
  return (
    <Card style={{ borderRadius: 26, paddingHorizontal: 20, paddingVertical: 18, marginTop: 0, marginBottom: 12 }}>
      <Txt size={19} weight="display">{t('home.payday.title')}</Txt>
      <Txt color="muted" style={{ marginTop: 4, marginBottom: 14 }}>{t('home.payday.note')}</Txt>
      <View style={{ flexDirection: 'row', gap: 10 }}>
        <Btn testID="payday-yes" height={52} size={17} style={{ flex: 1, width: 'auto' }} title={t('home.payday.yes')} onPress={() => { useAddMoney.getState().from('salary'); router.push('/add-money'); }} />
        <Btn testID="payday-no" height={52} kind="raised" style={{ flex: 1, width: 'auto' }} title={t('home.payday.no')} onPress={() => { onNotYet(); toast(t('home.payday.later')); }} />
      </View>
    </Card>
  );
}
