import type { HomeDto } from '@meezan/core/contracts/money/HomeDto';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { TourSpot } from '@/components/tour/TourSpot';
import { ExpenseFeed } from '@/components/money/ExpenseFeed';
import { useStepText } from '@/components/money/useStepText';
import { Btn } from '@/components/ui/Btn';
import { Heading } from '@/components/ui/Heading';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { TabScreen } from '@/components/ui/TabScreen';
import { Txt } from '@/components/ui/Txt';
import { Warn } from '@/components/ui/Warn';
import { useConnection } from '@/lib/api/connectionStore';
import { useDividendNews } from '@/lib/dividends/useDividendNews';
import { useFirstTour } from '@/lib/tour/useFirstTour';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useHomeNumbers } from '../hooks/useHomeNumbers';
import { useHomeTitles } from '../hooks/useHomeTitles';
import { AssistantCard } from './AssistantCard';
import { CoverSheet } from './CoverSheet';
import { EssentialsCard } from './EssentialsCard';
import { HomeTop } from './HomeTop';
import { InHand } from './InHand';
import { MonthCard } from './MonthCard';
import { MonthTasks } from './MonthTasks';
import { TrendCard } from './TrendCard';
import { WhySheet } from './WhySheet';

export function ReadyHome({ home }: { home: HomeDto }) {
  const { t } = useLocale();
  const money = useMoney();
  const stepText = useStepText();
  const online = useConnection((s) => s.online);
  const news = useDividendNews();
  const now = useHomeNumbers(home);
  const { title, next } = useHomeTitles(home.period);
  const [why, setWhy] = useState(false);
  const [covering, setCovering] = useState(false);
  useFirstTour();
  const over = now.toCover > 0;
  const gap = (home.monthlyShortfall ?? 0) > 0;
  const overExtras = now.extrasSpent - home.limits.extrasLimit;
  const savingsHurt = home.limits.savingsExpected < home.limits.savingsTarget;
  const noIncome = home.nextStep.code === 'recordIncome';
  const urgent = gap || over;
  // The division already says it, with its button.
  const move = !over && home.nextStep.code === 'fillEmergency' && (now.division?.emergency?.amount ?? 0) > 0;
  const record = <Btn key="expense" testID="add-expense" kind={urgent || noIncome ? 'panelSecond' : 'primary'} title={t('home.addExpense')} paired style={{ flex: noIncome ? 2 : 3 }} onPress={() => router.push('/expense')} />;
  const receive = <Btn key="money" testID="add-money" kind={noIncome ? 'primary' : 'panelSecond'} title={t('home.gotMoney')} paired style={{ flex: noIncome ? 3 : 2 }} onPress={() => router.push('/add-money')} />;
  return (
    <TabScreen
      tab={0}
      top={
        <HomeTop title={title} hasNotices={home.hasNotices || news.length > 0}>
          <TourSpot name="inHand"><InHand amount={now.inHand} next={next} onWhy={() => setWhy(true)} /></TourSpot>
          {gap ? <Btn title={t('home.closeGap')} style={{ marginTop: 14 }} onPress={() => router.push('/gap')} /> : over && !noIncome ? <Btn testID="cover" title={t('home.cover')} style={{ marginTop: 14 }} onPress={() => setCovering(true)} /> : null}
          <TourSpot name="record" style={{ flexDirection: 'row', gap: 10, marginTop: urgent ? 10 : 14 }}>
            {noIncome ? [receive, record] : [record, receive]}
          </TourSpot>
          {now.division ? <MonthTasks division={now.division} /> : null}
        </HomeTop>
      }
    >
      {online ? null : <Txt testID="offline" accessibilityLiveRegion="polite" size={15} weight="semibold" color="muted" style={{ marginBottom: 10 }}>{t('home.offline')}</Txt>}
      <EssentialsCard />
      {move ? null : <AssistantCard text={over && !noIncome ? t('step.cover.title', { amount: money(now.toCover) }) : stepText(home.nextStep).title} />}
      {!over && !noIncome && overExtras > 0 ? <View style={{ marginTop: -14, marginBottom: 12 }}><Warn title={t('home.overExtras', { amount: money(overExtras) })} text={savingsHurt ? t('home.savingsWillBe', { expected: money(home.limits.savingsExpected), target: money(home.limits.savingsTarget) }) : t('home.overExtras.note')} /></View> : null}
      <MonthCard home={home} essentialsSpent={now.essentialsSpent} extrasSpent={now.extrasSpent} onWhy={() => setWhy(true)} />
      {home.monthTrend.length > 1 ? <TrendCard months={home.monthTrend} /> : null}
      {now.recent.length ? (
        <View>
          <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginTop: 10 }}><Heading title={t('home.latest')} size={18} style={{ marginTop: 6 }} /><LinkBtn title={t('home.all')} size={16} onPress={() => router.push('/expense/all')} /></View>
          <ExpenseFeed items={now.recent} />
        </View>
      ) : null}
      <WhySheet open={why} onClose={() => setWhy(false)} inHand={now.inHand} />
      <CoverSheet open={covering} onClose={() => setCovering(false)} amount={now.toCover} overspent={Math.max(0, -now.inHand)} />
    </TabScreen>
  );
}
