import type { SetupStep } from '@meezan/core/contracts/money/SetupStep';
import { router } from 'expo-router';
import { useState } from 'react';
import { SetupLockSheet } from '@/components/money/SetupLockSheet';
import { Btn } from '@/components/ui/Btn';
import { Group } from '@/components/ui/Group';
import { Heading } from '@/components/ui/Heading';
import { Icon } from '@/components/ui/icons/Icon';
import { Row } from '@/components/ui/Row';
import { TabScreen } from '@/components/ui/TabScreen';
import { Txt } from '@/components/ui/Txt';
import { isolateName } from '@/lib/i18n/isolateName';
import { setupRoute } from '@/lib/money/setupRoute';
import { useAccount } from '@/lib/queries/useAccount';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { useAskedLater } from '../hooks/useAskedLater';
import { HomeTop } from './HomeTop';

/** Home before the money questions are done: one invitation, and what is open meanwhile. */
export function HomeSetup({ pending }: { pending: readonly SetupStep[] }) {
  const { t, count } = useLocale();
  const account = useAccount();
  const later = useAskedLater();
  const [locked, setLocked] = useState(false);
  const total = account.data?.details?.incomeKinds.includes('salary') === false ? 4 : 5;
  const started = pending.length < total;
  return (
    <TabScreen
      tab={0}
      top={
        <HomeTop title={t('home.hello', { name: isolateName(account.data?.details?.firstName ?? '') })} hasNotices={false}>
          <Txt size={32} weight="display" color="onPanel" style={{ marginTop: 14 }}>{t(started ? 'home.setup.resume' : 'home.setup.start')}</Txt>
          <Txt color="panelMuted" style={{ marginTop: 6 }}>{started ? t('home.setup.left', { questions: count('question', pending.length) }) : t('home.setup.note', { n: total })}</Txt>
          <Btn testID="setup-go" kind="green" height={58} title={t('home.setup.go')} style={{ marginTop: 14 }} onPress={() => router.push(setupRoute(pending))} />
          {later.setup ? null : <Btn kind="outline" height={58} title={t('common.later')} style={{ marginTop: 10 }} onPress={() => { later.putOff({ setup: true }); toast(t('home.setup.toast')); }} />}
        </HomeTop>
      }
    >
      <Heading title={t('home.explore')} />
      <Group>
        <Row title={t('dock.markets')} note={t('home.explore.markets')} onPress={() => router.navigate('/markets')} />
        <Row title={t('dock.decisions')} note={t('home.explore.decisions')} onPress={() => router.navigate('/decisions')} />
        <Row title={t('home.addExpense')} note={t('home.explore.locked')} chevron={false} end={<Icon name="lock" size={20} color="muted" />} onPress={() => setLocked(true)} testID="locked-expense" />
      </Group>
      <SetupLockSheet open={locked} onClose={() => setLocked(false)} pending={pending} total={total} />
    </TabScreen>
  );
}
