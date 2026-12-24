import type { CoverBody } from '@meezan/core/contracts/money/CoverBody';
import type { SavingsKind } from '@meezan/core/contracts/money/SavingsKind';
import { router } from 'expo-router';
import { useState } from 'react';
import { BottomSheet } from '@/components/ui/BottomSheet';
import { Btn } from '@/components/ui/Btn';
import { Group } from '@/components/ui/Group';
import { Hint } from '@/components/ui/Hint';
import { ListBones } from '@/components/ui/ListBones';
import { Row } from '@/components/ui/Row';
import { Txt } from '@/components/ui/Txt';
import { useErrorText } from '@/lib/errors/useErrorText';
import { isolateName } from '@/lib/i18n/isolateName';
import { undoMovement } from '@/lib/money/undoMovement';
import { useAddMoney } from '@/lib/money/addMoneyStore';
import { useMoney } from '@/lib/preferences/useMoney';
import { useCommitments } from '@/lib/queries/useCommitments';
import { useEmergency } from '@/lib/queries/useEmergency';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { useSavings } from '@/lib/queries/useSavings';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { coverSpending } from '../api/coverSpending';

/** Easiest and least costly first. */
const ORDER: readonly SavingsKind[] = ['cash', 'currency', 'funds', 'gold', 'certificate'];

/** Covering an overspend is a movement: it is never income and never an expense. */
export function CoverSheet({ open, onClose, amount, overspent }: { open: boolean; onClose(): void; amount: number; overspent: number }) {
  const { t } = useLocale();
  const money = useMoney();
  const errorText = useErrorText();
  const refresh = useRefreshMoney();
  const savings = useSavings(open);
  const commitments = useCommitments(open);
  const fund = useEmergency(open).data?.saved ?? 0;
  const [busy, setBusy] = useState(false);
  const cover = async (body: CoverBody) => {
    if (busy) return;
    setBusy(true);
    try {
      const { id } = await coverSpending(body);
      refresh();
      onClose();
      toast(t(`cover.done.${body.from}`), { undo: id === undefined ? undefined : () => void undoMovement(id).then(refresh) });
    } catch (error) {
      toast(errorText(error));
    } finally {
      setBusy(false);
    }
  };
  const list = [...(savings.data ?? [])].filter((x) => x.amount > 0).sort((a, b) => ORDER.indexOf(a.kind) - ORDER.indexOf(b.kind));
  const reserves = (commitments.data?.items ?? []).filter((x) => x.reservedSoFar > 0 && !x.gameya && !x.isPaidThisMonth);
  return (
    <BottomSheet open={open} onClose={onClose} title={t('cover.title', { amount: money(amount) })}>
      {!savings.data ? <ListBones rows={3} /> : list.length || fund > 0 ? (
        <>
          <Txt style={{ marginBottom: 12 }}>{t('cover.order')}</Txt>
          <Group surface="sheetSurface">
            {[fund > 0 ? <Row key="fund" testID="cover-fund" title={t('assistant.emergency')} note={fund < amount ? t('cover.partly', { amount: money(fund) }) : t('cover.leaves', { amount: money(fund - amount) })} onPress={() => void cover({ from: 'emergency', amount: Math.min(fund, amount) })} /> : null, ...list.map((x) => {
              const part = Math.min(x.amount, amount);
              const hint = x.kind === 'cash' ? '' : `، ${t(`cover.hint.${x.kind}`)}`;
              return <Row key={x.id} title={t(`savings.kind.${x.kind}`)} note={(part < amount ? t('cover.partly', { amount: money(part) }) : t('cover.leaves', { amount: money(x.amount - part) })) + hint} onPress={() => void cover({ from: 'savings', sourceId: x.id, amount: part })} />;
            })]}
          </Group>
        </>
      ) : <><Txt style={{ marginBottom: 14 }}>{t('cover.none')}</Txt><Btn title={t('cover.addSavings')} onPress={() => { onClose(); router.push('/savings/new'); }} /></>}
      <Group surface="sheetSurface" style={{ marginTop: 10 }}>
        {[
          ...reserves.map((x) => <Row key={x.id} title={t('cover.reserve', { name: isolateName(x.name || t(`commitment.${x.type}`)) })} note={t('cover.reserveNote')} onPress={() => void cover({ from: 'reserve', sourceId: x.id, amount: Math.min(x.reservedSoFar, amount) })} />),
          <Row key="income" title={t('home.gotMoney')} note={t('cover.income')} onPress={() => { onClose(); router.push('/add-money'); }} />,
          // A new debt covers what was overspent, never the commitments: it would only add to them.
          overspent > 0 ? <Row key="borrow" title={t('cover.borrow')} note={t('cover.borrowNote')} onPress={() => { onClose(); useAddMoney.getState().open({ source: 'notIncome', from: 'person', amount: overspent }); router.push('/add-money'); }} /> : null,
        ]}
      </Group>
      <Hint text={t('cover.foot')} />
    </BottomSheet>
  );
}
