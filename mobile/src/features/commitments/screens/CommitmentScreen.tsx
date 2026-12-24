import type { CommitmentDto } from '@meezan/core/contracts/money/CommitmentDto';
import { useLocalSearchParams } from 'expo-router';
import { useState } from 'react';
import { Header } from '@/components/ui/Header';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Screen } from '@/components/ui/Screen';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { commitmentsApi } from '../api/commitmentsApi';
import { CommitmentReview } from '../components/CommitmentReview';
import { bodyOf, draftOf } from '../hooks/commitmentDraft';

export function CommitmentScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const found = useCommitments().data?.items.find((x) => x.id === Number(id));
  return found ? <Edit commitment={found} /> : <Screen header={<Header onBack={goBack} />} />;
}

function Edit({ commitment }: { commitment: CommitmentDto }) {
  const { t } = useLocale();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const [draft, setDraft] = useState(() => draftOf(commitment));
  const { phase, run } = useBusy();
  const failed = (error: unknown) => toast(errorText(error));
  const remove = () => void commitmentsApi.remove(commitment.id).then(() => {
    refresh();
    goBack();
    toast(t('common.deleted'), { undo: () => void commitmentsApi.add(bodyOf(commitment.type, draftOf(commitment))).then(refresh, failed) });
  }, failed);
  return (
    <CommitmentReview
      type={commitment.type} draft={draft} onChange={setDraft} onBack={goBack} saveTitle={t('common.save')} phase={phase} end={<LinkBtn testID="delete" color="negative" title={t('common.delete')} onPress={remove} />}
      onSave={(body) => void run(() => commitmentsApi.update(commitment.id, body), () => { refresh(); goBack(); }, failed)}
    />
  );
}
