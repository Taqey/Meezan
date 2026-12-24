import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { Choice } from '@/components/ui/Choice';
import { DayGrid } from '@/components/ui/DayGrid';
import { Enter } from '@/components/ui/Enter';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { cairoToday } from '@/lib/dates/cairoToday';
import { dayParts } from '@/lib/dates/dayParts';
import { useSetupFlow } from '@/lib/money/useSetupFlow';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';

interface Range { fromDay: number; toDay: number }

const READY = [{ key: 'start', fromDay: 1, toDay: 5 }, { key: 'middle', fromDay: 14, toDay: 18 }, { key: 'end', fromDay: 25, toDay: 30 }] as const;
const inside = (day: number, { fromDay, toDay }: Range) => (fromDay <= toDay ? day >= fromDay && day <= toDay : day >= fromDay || day <= toDay);

/** Payday is a range. Inside it we ask whether the salary came instead of guessing. */
export function SetupPaydayScreen() {
  const { t } = useLocale();
  const flow = useSetupFlow('payday');
  const [picked, setPicked] = useState<Range | null>(null);
  const [first, setFirst] = useState<number | null>(null);
  const [own, setOwn] = useState(false);
  const now = picked ?? flow.setup?.payday ?? null;
  const ready = READY.find((r) => r.fromDay === now?.fromDay && r.toDay === now.toDay);
  const custom = own || (now !== null && !ready);
  const choose = (range: Range) => {
    setPicked(range);
    setTimeout(() => {
      if (flow.firstTime && inside(dayParts(cairoToday()).day, range)) router.push({ pathname: '/setup/payday-arrived', params: { from: range.fromDay, to: range.toDay } });
      else void flow.submit({ payday: range });
    }, 300);
  };
  const pickDay = (day: number) => {
    if (first === null) { setFirst(day); setPicked(null); return; }
    setFirst(null);
    choose({ fromDay: first, toDay: day });
  };
  return (
    <Screen header={<Header onBack={goBack} middle={flow.middle} end={flow.later} />}>
      <Title title={t('setup.payday.title')} note={t('setup.payday.note')} />
      <View style={{ gap: 12, marginTop: 22 }}>
        {READY.map((r) => <Choice key={r.key} on={!own && ready?.key === r.key} title={t(`setup.payday.${r.key}`)} note={t('setup.payday.range', { from: r.fromDay, to: r.toDay })} onPress={() => { setOwn(false); setFirst(null); choose({ fromDay: r.fromDay, toDay: r.toDay }); }} />)}
        <Choice on={custom} title={t('setup.payday.other')} note={custom && now ? t('setup.payday.range', { from: now.fromDay, to: now.toDay }) : undefined} onPress={() => { setOwn(true); setFirst(null); }} />
      </View>
      {custom ? (
        <Enter from="above" distance={14}>
          <Hint text={first === null ? t('setup.payday.pickFirst') : t('setup.payday.pickLast', { from: first })} />
          <DayGrid label={t('setup.payday.title')} isOn={(d) => (first !== null ? d === first : !!now && inside(d, now))} onPick={pickDay} />
        </Enter>
      ) : null}
    </Screen>
  );
}
