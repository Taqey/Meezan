import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { Btn } from '@/components/ui/Btn';
import { Group } from '@/components/ui/Group';
import { Header } from '@/components/ui/Header';
import { Hint } from '@/components/ui/Hint';
import { Screen } from '@/components/ui/Screen';
import { Title } from '@/components/ui/Title';
import { Toggle } from '@/components/ui/Toggle';
import { useErrorText } from '@/lib/errors/useErrorText';
import { saveText } from '@/lib/files/saveText';
import { useBusy } from '@/lib/motion/useBusy';
import { goBack } from '@/lib/nav/goBack';
import { keys } from '@/lib/queries/keys';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useSavings } from '@/lib/queries/useSavings';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { profileApi } from '../api/profileApi';
import type { ExportPart } from '../api/profileApi';

const PARTS: readonly ExportPart[] = ['expenses', 'commitments', 'savings', 'profile'];

export function DownloadScreen() {
  const { t } = useLocale();
  const errorText = useErrorText();
  const [picked, setPicked] = useState<readonly ExportPart[]>(PARTS);
  const { phase, run } = useBusy();
  const amounts: Partial<Record<ExportPart, number>> = {
    expenses: useQuery({ queryKey: [...keys.expenses, 'count'], queryFn: profileApi.countExpenses }).data,
    commitments: useCommitments().data?.items.length,
    savings: useSavings().data?.length,
  };
  const go = () => void run(async () => {
    const text = await profileApi.exportCsv(picked);
    // Excel needs the mark to read Arabic, and decoding the answer may have dropped it.
    return saveText(text.startsWith('\ufeff') ? text : `\ufeff${text}`, t('download.title'));
  }, (saved) => toast(t(saved ? 'download.done' : 'download.failed')), (cause) => toast(errorText(cause)));
  return (
    <Screen testID="download-page" header={<Header onBack={goBack} />} footer={<Btn testID="next" title={t(picked.length ? 'download.go' : 'download.pick')} disabled={!picked.length} phase={phase} onPress={go} />}>
      <Title title={t('download.title')} note={t('download.note')} />
      <Group style={{ marginTop: 18 }}>
        {PARTS.map((part) => <Toggle key={part} testID={`part-${part}`} title={t(`download.${part}`)} note={amounts[part] === undefined ? undefined : t('download.count', { n: amounts[part] })} on={picked.includes(part)} onChange={(on) => setPicked(PARTS.filter((x) => (x === part ? on : picked.includes(x))))} />)}
      </Group>
      <Hint text={t('download.warn')} />
    </Screen>
  );
}
