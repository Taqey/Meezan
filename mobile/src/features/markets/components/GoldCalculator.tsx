import type { GoldKarat } from '@meezan/core/contracts/money/GoldKarat';
import { GOLD_KARATS, POUND_GRAMS, POUND_KARAT } from '@meezan/core/gold/goldPrices';
import { goldValue } from '@meezan/core/gold/goldValue';
import { useState } from 'react';
import { View } from 'react-native';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Chip } from '@/components/ui/Chip';
import { Hint } from '@/components/ui/Hint';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';
import { WeightPad } from '@/components/ui/WeightPad';
import { formatNumber } from '@/lib/format/formatNumber';
import { isolate } from '@/lib/i18n/isolate';
import { useLocale } from '@/providers/useLocale';

/** What the gold in someone's hand brings now: always by what the shop pays. */
export function GoldCalculator({ buy21 }: { buy21: number }) {
  const { t } = useLocale();
  const [karat, setKarat] = useState<GoldKarat | 'pound'>(21);
  const [amount, setAmount] = useState(10);
  const [open, setOpen] = useState(false);
  const isPound = karat === 'pound';
  const value = isPound ? goldValue(amount * POUND_GRAMS, POUND_KARAT, buy21) : goldValue(amount, karat, buy21);
  const pick = (next: GoldKarat | 'pound') => { if ((next === 'pound') !== isPound) setAmount(next === 'pound' ? 1 : 10); setKarat(next); };
  const unit = t(isPound ? 'gold.unitPounds' : 'gold.unitGrams');
  return (
    <Card style={{ paddingVertical: 16 }}>
      <View accessibilityRole="radiogroup" accessibilityLabel={t('gold.karatLabel')} style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 8 }}>
        {GOLD_KARATS.map((k) => <Chip key={k} title={String(k)} label={t('gold.karat', { n: k })} on={karat === k} onPress={() => pick(k)} surface="raised" testID={`calc-${k}`} />)}
        <Chip title={t('gold.pound')} on={isPound} onPress={() => pick('pound')} surface="raised" testID="calc-pound" />
      </View>
      <View style={{ marginTop: 12 }}><Btn kind="second" testID="calc-weight" title={t(isPound ? 'gold.countOf' : 'gold.weightOf', { n: isolate(formatNumber(amount, 3)) })} onPress={() => setOpen(true)} /></View>
      <View testID="calc-value" style={{ marginTop: 14 }}>
        <Txt color="muted">{t('gold.worth')}</Txt>
        <RollingNumber value={Math.round(value)} size={44} />
      </View>
      <Hint text={t('gold.workmanship')} />
      <BottomSheet open={open} onClose={() => setOpen(false)} title={t(isPound ? 'gold.askCount' : 'gold.askWeight')}>
        <WeightPad key={String(isPound)} value={amount} onChange={setAmount} unit={unit} quick={isPound ? [1, 2, 5, 10] : [5, 10, 20, 50]} />
      </BottomSheet>
    </Card>
  );
}
