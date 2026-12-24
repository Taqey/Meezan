import { useState } from 'react';
import { View } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { Card } from '@/components/ui/Card';
import { Txt } from '@/components/ui/Txt';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useMoney } from '@/lib/preferences/useMoney';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useSaveSetup } from '@/lib/queries/useSaveSetup';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';

/** Asked once, when what is really spent is far from what the person said. Nothing changes without their answer. */
export function EssentialsCard() {
  const { t } = useLocale();
  const money = useMoney();
  const errorText = useErrorText();
  const setup = useMoneySetup().data;
  const save = useSaveSetup();
  const [busy, setBusy] = useState(false);
  const spent = setup?.essentialsSpent;
  if (!setup || spent === undefined) return null;
  const answer = async (body: Parameters<typeof save>[0], after?: string) => {
    if (busy) return;
    setBusy(true);
    try { await save(body); if (after) toast(after); } catch (error) { toast(errorText(error)); } finally { setBusy(false); }
  };
  return (
    <Card style={{ marginTop: 0, marginBottom: 12, paddingHorizontal: 18, paddingVertical: 16 }}>
      <Txt size={18} weight="semibold">{t('essentials.spentTitle', { amount: money(spent) })}</Txt>
      <Txt size={16} color="muted" style={{ marginTop: 2 }}>{t('essentials.spentNote', { amount: money(setup.essentials) })}</Txt>
      <View style={{ flexDirection: 'row', gap: 10, marginTop: 12 }}>
        <Btn testID="essentials-update" paired height={48} title={t('essentials.update')} style={{ flex: 1 }} onPress={() => void answer({ essentials: spent }, t('common.saved'))} />
        <Btn testID="essentials-keep" kind="raised" paired height={48} title={t('essentials.keep')} style={{ flex: 1 }} onPress={() => void answer({ keepEssentials: true })} />
      </View>
    </Card>
  );
}
