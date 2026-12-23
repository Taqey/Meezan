import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import type { CommitmentType } from '@meezan/core/contracts/money/CommitmentType';
import { router } from 'expo-router';
import { useState } from 'react';
import { View } from 'react-native';
import { Header } from '@/components/ui/Header';
import { Heading } from '@/components/ui/Heading';
import { Screen } from '@/components/ui/Screen';
import { TileGrid } from '@/components/ui/TileGrid';
import { Title } from '@/components/ui/Title';
import { Wizard } from '@/components/wizard/Wizard';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useSetupFlow } from '@/lib/money/useSetupFlow';
import { useBusy } from '@/lib/motion/useBusy';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { commitmentsApi } from '../api/commitmentsApi';
import { CommitmentReview } from '../components/CommitmentReview';
import { newDraft } from '../hooks/commitmentDraft';
import type { CommitmentDraft } from '../hooks/commitmentDraft';
import { commitmentGroups } from '../hooks/commitmentKinds';
import { settleCommitment } from '../hooks/settleCommitment';
import { useCommitmentQuestions } from '../hooks/useCommitmentQuestions';

/** Type first, then one question per screen, then the review. */
export function NewCommitmentScreen() {
  const { t } = useLocale();
  const flow = useSetupFlow('commitments');
  const [type, setType] = useState<CommitmentType | null>(null);
  if (type) return <Steps type={type} onExit={() => setType(null)} />;
  return (
    <Screen header={<Header onBack={goBack} middle={flow.middle} />}>
      <Title title={t('commitments.what')} note={t('commitments.whatNote')} />
      {commitmentGroups.map((g) => (
        <View key={g.key}>
          <Heading title={t(g.key === 'debts' ? 'commitments.groupDebts' : 'commitments.groupDated')} style={{ marginBottom: 0 }} />
          <TileGrid<CommitmentType> items={g.types.map((x) => ({ key: x, title: t(`commitment.${x}`), icon: `commitment.${x}` as const }))} onPick={setType} />
        </View>
      ))}
    </Screen>
  );
}

function Steps({ type, onExit }: { type: CommitmentType; onExit(): void }) {
  const { t } = useLocale();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const questions = useCommitmentQuestions(type);
  const [draft, setDraft] = useState<CommitmentDraft>(() => newDraft(type));
  const [reviewing, setReviewing] = useState(false);
  const { phase, run } = useBusy();
  if (!reviewing) return <Wizard questions={questions} initial={draft} settle={settleCommitment} context={t(`commitment.${type}`)} onExit={onExit} onDone={(a) => { setDraft(a); setReviewing(true); }} />;
  const save = (body: CommitmentBody) => void run(() => commitmentsApi.add(body), () => { refresh(); router.dismissTo('/commitments'); }, (error) => toast(errorText(error)));
  return <CommitmentReview type={type} draft={draft} onChange={setDraft} onBack={() => setReviewing(false)} onSave={save} saveTitle={t('commitments.save')} phase={phase} />;
}
