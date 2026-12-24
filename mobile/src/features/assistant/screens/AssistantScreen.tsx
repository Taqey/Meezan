import type { AssistantDto } from '@meezan/core/contracts/assistant/AssistantDto';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { TourSpot } from '@/components/tour/TourSpot';
import { Bone } from '@/components/ui/Bone';
import { Group } from '@/components/ui/Group';
import { Heading } from '@/components/ui/Heading';
import { HiddenBanner } from '@/components/ui/HiddenBanner';
import { Hint } from '@/components/ui/Hint';
import { IconTile } from '@/components/ui/icons/IconTile';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Load } from '@/components/ui/Load';
import { Row } from '@/components/ui/Row';
import { TabScreen } from '@/components/ui/TabScreen';
import { useMoney } from '@/lib/preferences/useMoney';
import { useMoneySetup } from '@/lib/queries/useMoneySetup';
import { useLocale } from '@/providers/useLocale';
import { AnswersSheet } from '../components/AnswersSheet';
import { AssistantPath } from '../components/AssistantPath';
import { HealthHero } from '../components/HealthHero';
import { NextStepPanel } from '../components/NextStepPanel';
import { useHealth, useOverview } from '../hooks/useAssistantData';

/** About the height of the health box, so nothing jumps when it arrives. */
const HERO = 318;

export function AssistantScreen() {
  const { t } = useLocale();
  const overview = useOverview();
  const [answers, setAnswers] = useState(false);
  const ready = overview.data !== undefined && overview.data.step.code !== 'setup';
  return (
    <TabScreen tab={1} title={t('dock.assistant')} end={ready ? <LinkBtn testID="change-answers" title={t('assistant.changeAnswers')} onPress={() => setAnswers(true)} /> : undefined}>
      <Load query={overview} bones={<View testID="loading" style={{ gap: 14 }}><Bone height={HERO} radius={28} /><Bone height={212} radius={28} /></View>}>{(data) => <Content data={data} ready={ready} />}</Load>
      <AnswersSheet open={answers} onClose={() => setAnswers(false)} />
    </TabScreen>
  );
}

function Content({ data, ready }: { data: AssistantDto; ready: boolean }) {
  const { t } = useLocale();
  const money = useMoney();
  const pending = useMoneySetup().data?.pending ?? [];
  const health = useHealth(ready);
  return (
    <View>
      <HiddenBanner />
      {ready ? <Load query={health} bones={<Bone height={HERO} radius={28} style={{ marginTop: 4, marginBottom: 10 }} />}>{(data) => <TourSpot name="health"><HealthHero health={data} /></TourSpot>}</Load> : null}
      <NextStepPanel step={data.step} started={!!data.path.find((x) => x.code === 'invest')?.started} pending={pending} />
      <Heading title={t('assistant.path')} />
      <AssistantPath path={data.path} ready={ready} pending={pending} />
      <Group style={{ marginTop: 14 }}>
        {ready ? <Row testID="savings" icon={<IconTile kind="savings.cash" />} title={t('assistant.savings')} note={data.savingsTotal ? money(data.savingsTotal) : t('assistant.savingsNone')} onPress={() => router.push(data.savingsTotal ? '/savings' : '/savings/new')} /> : null}
        <Row icon={<IconTile kind="goal" />} title={t('assistant.ask')} note={t('assistant.askNote')} onPress={() => router.navigate('/decisions')} />
      </Group>
      <Hint text={t('assistant.foot')} />
    </View>
  );
}
