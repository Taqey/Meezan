import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { ExpenseFeed } from '@/components/money/ExpenseFeed';
import { useStepText } from '@/components/money/useStepText';
import { Btn } from '@/components/ui/Btn';
import { Heading } from '@/components/ui/Heading';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { TabScreen } from '@/components/ui/TabScreen';
import { Txt } from '@/components/ui/Txt';
import { Warn } from '@/components/ui/Warn';
import { useConnection } from '@/lib/api/connectionStore';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useAskedLater } from '../hooks/useAskedLater';
import { useHomeNumbers } from '../hooks/useHomeNumbers';
import { useHomeTitles } from '../hooks/useHomeTitles';
import { AssistantCard } from './AssistantCard';
import { CoverSheet } from './CoverSheet';
import { HomeTop } from './HomeTop';
import { InHand } from './InHand';
import { MonthCard } from './MonthCard';
import { PaydayCard } from './PaydayCard';
import { TrendCard } from './TrendCard';
import { WhySheet } from './WhySheet';

export function ReadyHome({ home }: { home: HomeDto }) {
  const { t } = useLocale();
  const money = useMoney();
  const stepText = useStepText();
  const online = useConnection((s) => s.online);
  const now = useHomeNumbers(home);
  const { title, next, salary } = useHomeTitles(home.period);
  const { payday, putOff } = useAskedLater();
  const [why, setWhy] = useState(false);
  const [covering, setCovering] = useState(false);
  const over = now.inHand < 0;
  const gap = (home.monthlyShortfall ?? 0) > 0;
  const overExtras = now.extrasSpent - home.limits.extrasLimit;
  const noIncome = home.nextStep.code === 'recordIncome';
  const urgent = gap || over;
  const record = <Btn key="expense" testID="add-expense" kind={urgent || noIncome ? 'outline' : 'green'} height={58} title={t('home.addExpense')} paired style={{ flex: noIncome ? 2 : 3 }} onPress={() => router.push('/expense')} />;
  const receive = <Btn key="money" testID="add-money" kind={noIncome ? 'green' : 'outline'} height={58} title={t('home.gotMoney')} paired style={{ flex: noIncome ? 3 : 2 }} onPress={() => router.push('/add-money')} />;
  const askPayday = salary && home.period.paydayWindow && payday !== home.period.start;
  return (
    <TabScreen
      tab={0}
      top={
        <HomeTop title={title} hasNotices={home.hasNotices}>
          <InHand amount={now.inHand} reserved={home.reserved} next={next} onWhy={() => setWhy(true)} />
          {gap ? <Btn kind="green" title={t('home.closeGap')} style={{ marginTop: 14 }} onPress={() => router.push('/gap')} /> : over && !noIncome ? <Btn testID="cover" kind="green" title={t('home.cover')} style={{ marginTop: 14 }} onPress={() => setCovering(true)} /> : null}
          <View style={{ flexDirection: 'row', gap: 10, marginTop: urgent ? 10 : 14 }}>
            {noIncome ? [receive, record] : [record, receive]}
          </View>
        </HomeTop>
      }
    >
      {online ? null : <Txt testID="offline" accessibilityLiveRegion="polite" size={15} weight="semibold" color="muted" style={{ marginBottom: 10 }}>{t('home.offline')}</Txt>}
      {askPayday ? <PaydayCard onNotYet={() => putOff({ payday: home.period.start })} /> : null}
      <AssistantCard text={over && !noIncome ? t('step.cover.title', { amount: money(-now.inHand) }) : stepText(home.nextStep).title} />
      {!over && !noIncome && overExtras > 0 ? <View style={{ marginTop: -14, marginBottom: 12 }}><Warn title={t('home.overExtras', { amount: money(overExtras) })} text={t('home.savingsWillBe', { expected: money(home.limits.savingsExpected), target: money(home.limits.savingsTarget) })} /></View> : null}
      <MonthCard home={home} essentialsSpent={now.essentialsSpent} extrasSpent={now.extrasSpent} onWhy={() => setWhy(true)} />
      {home.monthTrend.length > 1 ? <TrendCard months={home.monthTrend} /> : null}
      {now.recent.length ? (
        <View>
          <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginTop: 10 }}><Heading title={t('home.latest')} size={18} style={{ marginTop: 6 }} /><LinkBtn title={t('home.all')} size={16} onPress={() => router.push('/expense/all')} /></View>
          <ExpenseFeed items={now.recent} />
        </View>
      ) : null}
      <WhySheet open={why} onClose={() => setWhy(false)} inHand={now.inHand} reserved={home.reserved} />
      <CoverSheet open={covering} onClose={() => setCovering(false)} amount={Math.max(0, -now.inHand)} />
    </TabScreen>
  );
}
