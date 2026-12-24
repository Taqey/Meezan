import { router } from 'expo-router';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Group } from '@/components/ui/Group';
import { Row } from '@/components/ui/Row';
import { useAccount } from '@/lib/queries/useAccount';
import { useLocale } from '@/providers/useLocale';

type Target = '/profile/edit/income' | '/profile/edit/dependants' | '/commitments' | '/budget' | '/savings';

export function AnswersSheet({ open, onClose }: { open: boolean; onClose(): void }) {
  const { t } = useLocale();
  const details = useAccount().data?.details;
  const go = (to: Target) => () => { onClose(); router.push(to); };
  return (
    <BottomSheet open={open} onClose={onClose} title={t('answers.title')}>
      <Group surface="sheetSurface">
        <Row title={t('answers.income')} note={details?.incomeKinds.map((k) => t(`incomeKind.${k}`)).join('، ')} onPress={go('/profile/edit/income')} />
        <Row title={t('answers.dependants')} value={details?.dependants ? String(details.dependants) : t('common.nobody')} onPress={go('/profile/edit/dependants')} />
        <Row title={t('answers.commitments')} onPress={go('/commitments')} />
        <Row title={t('answers.budget')} onPress={go('/budget')} />
        <Row title={t('answers.savings')} onPress={go('/savings')} />
      </Group>
    </BottomSheet>
  );
}
