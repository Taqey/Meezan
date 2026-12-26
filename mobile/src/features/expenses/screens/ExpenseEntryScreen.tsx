import { useEffect, useState } from 'react';
import { View } from 'react-native';
import { AmountDisplay } from '@/components/ui/AmountDisplay';
import { Btn } from '@/components/ui/Btn';
import { Chip } from '@/components/ui/Chip';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { NumberPad } from '@/components/ui/NumberPad';
import { Screen } from '@/components/ui/Screen';
import { Txt } from '@/components/ui/Txt';
import { typeDigit } from '@/components/ui/typeDigit';
import { useShort } from '@/components/ui/useShort';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useEditedExpense } from '@/lib/expenses/draftExpenseStore';
import { useCategories } from '@/lib/expenses/useCategories';
import { formatNumber } from '@/lib/format/formatNumber';
import { useBusy } from '@/lib/motion/useBusy';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { DaySwitch } from '../components/DaySwitch';
import { KindSheet } from '../components/KindSheet';
import { useSaveExpense } from '../hooks/useSaveExpense';
import { useUsual } from '../hooks/useUsual';

/** Amount, then one of the usual things: a repeat takes two taps. */
export function ExpenseEntryScreen() {
  const { t } = useLocale();
  const short = useShort();
  const errorText = useErrorText();
  const { byId } = useCategories();
  const { add, change, remove } = useSaveExpense();
  const { phase, run } = useBusy();
  const [old] = useState(() => useEditedExpense.getState().expense);
  // Together, so that the keys and the items never depend on the amount and are not redrawn while typing.
  const [{ amount }, setTyped] = useState({ amount: old?.amount ?? 0, suggested: old !== null });
  const [kind, setKind] = useState(old?.categoryId);
  const [note, setNote] = useState(old?.note);
  const [on, setOn] = useState(old?.on ?? cairoToday());
  const [sheet, setSheet] = useState(false);
  const [session, setSession] = useState({ count: 0, total: 0 });
  const [action, setAction] = useState<'save' | 'another' | null>(null);
  const usual = useUsual(kind);
  useEffect(() => () => useEditedExpense.getState().edit(null), []);

  const choose = (id: number, own?: string) => {
    setKind(id);
    setNote(own);
    // What they usually pay follows the item until they type their own.
    const usually = usual.find((x) => x.categoryId === id)?.averageAmount ?? 0;
    if (!old) setTyped((now) => (!now.amount || now.suggested ? { amount: usually, suggested: usually > 0 } : now));
  };
  const name = note || (kind === undefined ? '' : (byId(kind)?.name ?? ''));
  const ready = amount > 0 && kind !== undefined;
  const title = !ready ? t(kind !== undefined ? 'entry.typeAmount' : amount ? 'entry.pickKind' : 'entry.save') : old ? t('entry.saveEdit') : t('entry.saveNamed', { amount: formatNumber(amount), name });
  const close = (say: () => void) => { goBack(); say(); };
  const failed = (error: unknown) => { setAction(null); toast(errorText(error)); };
  const save = () => {
    if (kind === undefined) return;
    setAction('save');
    const input = { amount, categoryId: kind, on, note };
    void run(() => (old ? change(old, input) : add(input)), close, failed);
  };
  const addAnother = () => {
    if (kind === undefined || old) return;
    const savedAmount = amount;
    setAction('another');
    const input = { amount: savedAmount, categoryId: kind, on, note };
    void run(
      () => add(input),
      (say) => {
        say();
        setSession((s) => ({ count: s.count + 1, total: s.total + savedAmount }));
        setTyped({ amount: 0, suggested: false });
        setKind(undefined);
        setNote(undefined);
        setAction(null);
      },
      failed,
    );
  };
  return (
    <Screen
      stretch testID="expense-entry"
      header={
        <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', minHeight: 52 }}>
          <View style={{ gap: 2 }}>
            <Txt accessibilityRole="header" size={20} weight="display">{t(old ? 'entry.editTitle' : 'entry.title')}</Txt>
            {!old && session.count > 0 ? <Txt testID="session-count" size={13.5} color="accent" weight="semibold">{t('entry.addedCount', { count: session.count, total: formatNumber(session.total) })}</Txt> : null}
          </View>
          <View style={{ flexDirection: 'row', gap: 8 }}>
            {old ? <LinkBtn testID="delete" color="negative" title={t('common.delete')} onPress={() => void remove(old).then(close, failed)} /> : null}
            <LinkBtn testID="cancel" title={t(!old && session.count > 0 ? 'common.done' : 'entry.cancel')} onPress={goBack} />
          </View>
        </View>
      }
      footer={
        <View style={{ width: '100%' }}>
          <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', marginBottom: short ? 2 : 8 }}><Txt weight="semibold">{t('entry.what')}</Txt>{usual.length ? <LinkBtn testID="all-kinds" size={16} title={t('entry.allKinds')} onPress={() => setSheet(true)} /> : null}</View>
          {usual.length ? null : <Btn small kind="second" testID="all-kinds" title={t('entry.choose')} onPress={() => setSheet(true)} />}
          <View accessibilityRole="radiogroup" accessibilityLabel={t('entry.usual')} style={{ flexDirection: 'row', flexWrap: 'wrap', gap: 8, maxHeight: short ? 46 : 100, overflow: 'hidden' }}>
            {usual.map((x) => <Chip key={x.categoryId} testID={`usual-${byId(x.categoryId)?.slug}`} title={x.name} extra={x.averageAmount ? formatNumber(x.averageAmount) : undefined} on={kind === x.categoryId} fill="accent" onColor="onAccent" onPress={() => choose(x.categoryId)} />)}
          </View>
          <DaySwitch value={on} onChange={setOn} />
          <NumberPad extra="00" onKey={(key) => setTyped((now) => ({ amount: typeDigit(now.amount, key, now.suggested), suggested: false }))} />
          {old ? (
            <Btn testID="save" title={title} disabled={!ready} phase={phase} onPress={save} />
          ) : (
            <View style={{ flexDirection: 'row', gap: 10 }}>
              <Btn paired kind="second" testID="add-another" title={t('entry.addAnother')} disabled={!ready} phase={action === 'another' ? phase : 'idle'} style={{ flex: 1 }} onPress={addAnother} />
              <Btn paired testID="save" title={title} disabled={!ready} phase={action === 'save' ? phase : 'idle'} style={{ flex: 1 }} onPress={save} />
            </View>
          )}
        </View>
      }
    >
      <AmountDisplay value={amount} unit={t('common.pounds')} />
      <KindSheet open={sheet} onClose={() => setSheet(false)} selected={kind} onPick={choose} />
    </Screen>
  );
}
