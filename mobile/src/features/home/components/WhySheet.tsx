import { router } from 'expo-router';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Fact } from '@/components/ui/Fact';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Load } from '@/components/ui/Load';
import { Txt } from '@/components/ui/Txt';
import { usePreferences } from '@/lib/preferences/preferencesStore';
import { useMoney } from '@/lib/preferences/useMoney';
import { useMonth } from '@/lib/queries/useMonth';
import { useLocale } from '@/providers/useLocale';

/** Every number behind the amount in hand. */
export function WhySheet({ open, onClose, inHand, reserved }: { open: boolean; onClose(): void; inHand: number; reserved: number }) {
  const { t } = useLocale();
  const money = useMoney();
  const { hideAmounts, update } = usePreferences();
  const month = useMonth(open);
  return (
    <BottomSheet open={open} onClose={onClose} title={t('common.howComputed')}>
      <Load query={month}>{(m) => {
        const received = m.received + m.extraIncome;
        const paid = Math.max(0, received + m.fromSavings - m.essentials - m.extras - m.movedToSavings - inHand);
        const lines = [['why.fromSavings', m.fromSavings], ['why.essentials', -m.essentials], ['why.extras', -m.extras], ['why.commitments', -paid], ['why.moved', -m.movedToSavings]] as const;
        return (
          <View>
            <Fact first title={t('why.received')} value={money(received)} />
            {lines.filter(([, value]) => Math.round(value) !== 0).map(([key, value]) => <Fact key={key} title={t(key)} value={money(value)} />)}
            <Fact strong title={t('home.inHand')} value={money(inHand)} />
            {reserved ? <Fact title={t('why.reserved')} value={money(reserved)} /> : null}
          </View>
        );
      }}</Load>
      <Txt weight="semibold" style={{ marginTop: 14 }}>{t('why.rule')}</Txt>
      <Txt color="muted" style={{ marginTop: 8 }}>{t('why.essentialsAre')}</Txt>
      <Txt color="muted" style={{ marginTop: 8 }}>{t('why.extrasAre')}</Txt>
      <View style={{ gap: 10, marginTop: 18 }}>
        <Btn kind="soft" title={t('why.edit')} onPress={() => { onClose(); router.push('/budget'); }} />
        <LinkBtn title={t(hideAmounts ? 'why.show' : 'why.hide')} onPress={() => update({ hideAmounts: !hideAmounts })} />
      </View>
    </BottomSheet>
  );
}
