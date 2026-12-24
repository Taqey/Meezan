import type { EmergencyPartDto } from '@meezan/core/contracts/money/EmergencyPartDto';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { EmergencyFacts } from '@/components/money/EmergencyFacts';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { DoneButton } from '@/components/ui/DoneButton';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { useErrorText } from '@/lib/errors/useErrorText';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { emergencyFund } from '@/lib/money/emergencyFund';
import { undoMovement } from '@/lib/money/undoMovement';
import { useMoney } from '@/lib/preferences/useMoney';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

/** The emergency fund's part of the month. Why it is this much opens on tap. */
export function EmergencyTask({ part }: { part: EmergencyPartDto }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const [why, setWhy] = useState(false);
  const { amount, moved, movementId, facts, taken } = part;
  const percent = isolate(formatPercent(part.percent));
  const has = (fact: (typeof facts)[number]) => facts.includes(fact);
  const done = amount <= 0 && moved > 0;
  const note = taken ? t('division.taken', { amount: money(taken) }) : done ? t('division.moved') : amount <= 0 ? t(has('waitsForMore') ? 'division.waits' : has('spent') ? 'division.spent' : 'division.noRoom')
    : moved > 0 ? t('division.more', { amount: money(moved) }) : has('spent') ? t('division.less') : t('division.percent', { percent });
  const title = t('division.emergency');
  const takeBack = async (id: number | undefined) => { if (id === undefined) return; try { await undoMovement(id); refresh(); } catch (error) { toast(errorText(error)); } };
  const change = async (next: boolean) => {
    try {
      if (next) {
        const { id } = await emergencyFund.transfer(amount);
        toast(t('division.moved'), { undo: () => void takeBack(id) });
      } else if (movementId !== undefined) await undoMovement(movementId);
      refresh();
      return true;
    } catch (error) { toast(errorText(error)); return false; }
  };
  const shown = done ? moved : amount;
  return (
    <View style={{ flexDirection: 'row', alignItems: 'center', gap: 8, minHeight: 60, borderTopWidth: 1, borderTopColor: c.panelLine }}>
      <Tap testID="division-emergency" onPress={() => setWhy(true)} ripple="onPanel" scale={0.99} label={`${title}: ${money(shown)}. ${note}. ${t('common.howComputed')}`} style={{ flex: 1, minHeight: 56, paddingVertical: 8, flexDirection: 'row', alignItems: 'center', gap: 8 }}>
        <View style={{ flex: 1 }}><Txt weight="semibold" color="onPanel" line={1.35}>{title}</Txt><Txt size={15} line={1.35} color="panelMuted">{note}</Txt></View>
        {shown > 0 ? <Txt size={18} weight="semibold" color={done ? 'panelMuted' : 'onPanel'}>{money(shown)}</Txt> : null}
      </Tap>
      {shown > 0 ? <DoneButton testID="division-move" title={t('step.emergency.action')} label={`${t('step.emergency.action')}: ${money(amount)}`} undoLabel={`${t('common.undo')}: ${money(moved)}`} done={done} onChange={change} /> : null}
      <BottomSheet open={why} onClose={() => setWhy(false)} title={t('common.howComputed')}>
        {part.percent > 0 ? <Txt weight="semibold" size={18} style={{ marginBottom: 6 }}>{t('emergency.part', { percent })}</Txt> : null}
        <EmergencyFacts facts={facts} />
        <Btn kind="second" title={t('division.open')} style={{ marginTop: 16 }} onPress={() => { setWhy(false); router.push('/emergency'); }} />
      </BottomSheet>
    </View>
  );
}
