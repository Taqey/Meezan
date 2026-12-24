import type { EmergencyPartDto } from '@meezan/core/contracts/money/EmergencyPartDto';
import type { MoneyDivisionDto } from '@meezan/core/contracts/money/MoneyDivisionDto';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { EmergencyFacts } from '@/components/money/EmergencyFacts';
import { useMoveToEmergency } from '@/components/money/useMoveToEmergency';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Icon } from '@/components/ui/icons/Icon';
import { Tap } from '@/components/ui/Tap';
import { Txt } from '@/components/ui/Txt';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';

const LINE = { flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 50, borderTopWidth: 1 } as const;

/** The money in hand in three lines that add up to it: commitments, the emergency fund, and what is left for the month. */
export function MoneyDivision({ division }: { division: MoneyDivisionDto }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const { reserved, left } = division;
  // Overspent: the shortage says it all.
  const emergency = division.emergency && (division.emergency.amount > 0 || division.emergency.moved > 0 || left >= 0) ? division.emergency : undefined;
  // One line would only repeat the money in hand.
  if (reserved <= 0 && !emergency) return null;
  const leftTitle = t(left < 0 ? 'division.short' : 'division.left');
  const line = [LINE, { borderTopColor: c.panelLine }];
  return (
    <View testID="division" style={{ marginTop: 10 }}>
      {reserved > 0 ? (
        <Tap testID="division-reserved" onPress={() => router.push('/commitments')} ripple="onPanel" scale={0.99} label={`${t('division.reserved')}: ${money(reserved)}`} style={line}>
          <Txt weight="semibold" color="onPanel" style={{ flex: 1 }}>{t('division.reserved')}</Txt>
          <Txt size={18} weight="semibold" color="onPanel">{money(reserved)}</Txt>
          <Icon name="chevron" size={18} color="panelMuted" flip />
        </Tap>
      ) : null}
      {emergency ? <EmergencyLine part={emergency} /> : null}
      <View accessible accessibilityLabel={`${leftTitle}: ${money(Math.abs(left))}`} testID="division-left" style={line}>
        <Txt weight="semibold" color="onPanel" style={{ flex: 1 }}>{leftTitle}</Txt>
        <Txt size={24} weight="display" color={left < 0 ? 'figureDown' : 'onPanel'}>{money(Math.abs(left))}</Txt>
      </View>
    </View>
  );
}

function EmergencyLine({ part }: { part: EmergencyPartDto }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const { phase, move } = useMoveToEmergency();
  const [why, setWhy] = useState(false);
  const { amount, moved, facts } = part;
  const percent = isolate(formatPercent(part.percent));
  const spent = facts.includes('spent');
  const done = amount <= 0 && moved > 0;
  const note = done ? t('division.moved', { amount: money(moved) }) : amount <= 0 ? t(spent ? 'division.spent' : 'division.noRoom') : moved > 0 ? t('division.more', { amount: money(moved) }) : spent ? t('division.less') : t('division.percent', { percent });
  const title = t('division.emergency');
  return (
    <View style={[LINE, { borderTopColor: c.panelLine }]}>
      <Tap testID="division-emergency" onPress={() => setWhy(true)} ripple="onPanel" scale={0.99} label={`${title}: ${done ? '' : `${money(amount)}. `}${note}. ${t('common.howComputed')}`} style={{ flex: 1, minHeight: 50, paddingVertical: 6, flexDirection: 'row', alignItems: 'center', gap: 10 }}>
        <View style={{ flex: 1 }}><Txt weight="semibold" color="onPanel" line={1.35}>{title}</Txt><Txt size={15} line={1.35} color="panelMuted">{note}</Txt></View>
        {done ? <Icon name="check" size={20} stroke={3} color="figureUp" /> : <Txt size={18} weight="semibold" color="onPanel">{money(amount)}</Txt>}
      </Tap>
      {amount > 0 ? <Btn testID="division-move" kind="outline" paired height={44} size={15} title={t('step.emergency.action')} label={`${t('step.emergency.action')}: ${money(amount)}`} phase={phase} onPress={() => move(amount)} /> : null}
      <BottomSheet open={why} onClose={() => setWhy(false)} title={t('common.howComputed')}>
        <Txt weight="semibold" size={18} style={{ marginBottom: 6 }}>{t('emergency.part', { percent })}</Txt>
        <EmergencyFacts facts={facts} />
        <Btn kind="soft" title={t('division.open')} style={{ marginTop: 16 }} onPress={() => { setWhy(false); router.push('/emergency'); }} />
      </BottomSheet>
    </View>
  );
}
