import { addDays } from '@meezan/core/money/dates/addDays';
import { useRef, useState } from 'react';
import { View } from 'react-native';
import type { TextInputInstance } from 'react-native';
import { Btn } from '@/components/ui/Btn';
import { CalendarSheet } from '@/components/ui/CalendarSheet';
import { Field } from '@/components/ui/Field';
import { Header } from '@/components/ui/Header';
import { Icon } from '@/components/ui/icons/Icon';
import { Screen } from '@/components/ui/Screen';
import { Tap } from '@/components/ui/Tap';
import { Title } from '@/components/ui/Title';
import { Txt } from '@/components/ui/Txt';
import { useWarningText } from '@/components/money/useWarningText';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useDates } from '@/lib/dates/useDates';
import { useErrorText } from '@/lib/errors/useErrorText';
import { useBusy } from '@/lib/motion/useBusy';
import { useMoney } from '@/lib/preferences/useMoney';
import { useRefreshMoney } from '@/lib/queries/useRefreshMoney';
import { toast } from '@/lib/toast/toast';
import { goBack } from '@/lib/nav/goBack';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { expensesApi } from '../api/expensesApi';
import { KindSheet } from '../components/KindSheet';
import { NotebookRows } from '../components/NotebookRows';
import type { NotebookRow } from '../hooks/useNotebook';
import { useNotebook } from '../hooks/useNotebook';

/** Pick a day and type the lines as they are written on paper; several can be pasted at once. */
export function NotebookScreen() {
  const { c } = useTheme();
  const { t, count } = useLocale();
  const dates = useDates();
  const money = useMoney();
  const errorText = useErrorText();
  const warningText = useWarningText();
  const refresh = useRefreshMoney();
  const book = useNotebook();
  const { phase, run } = useBusy();
  const [line, setLine] = useState('');
  const [error, setError] = useState('');
  const [calendar, setCalendar] = useState(false);
  const [asking, setAsking] = useState<NotebookRow | null>(null);
  const input = useRef<TextInputInstance>(null);
  const today = cairoToday();
  const add = () => { if (book.add([line])) { setLine(''); setError(''); } else setError(t('notebook.noAmount')); input.current?.focus(); };
  const change = (text: string) => {
    setError('');
    if (!text.includes('\n')) { setLine(text); return; }
    const lines = text.split(/\n+/).filter((x) => x.trim());
    setLine('');
    if (book.add(lines) < lines.length) setError(t('notebook.someNoAmount'));
  };
  const save = () => {
    const first = book.rows.find((x) => x.categoryId === undefined);
    if (first) { setAsking(first); return; }
    const expenses = book.rows.map((x) => ({ clientId: x.id, amount: x.amount, categoryId: x.categoryId ?? 0, on: x.on, note: x.text || undefined }));
    void run(() => expensesApi.addMany({ expenses }), ({ warning }) => { refresh(); goBack(); toast(warning ? warningText(warning) : t('entry.doneMany', { expenses: count('expense', expenses.length) }), { long: !!warning }); }, (cause) => toast(errorText(cause)));
  };
  const arrow = (by: 1 | -1) => (
    <Tap onPress={() => book.setDay(addDays(book.day, by))} disabled={by > 0 && book.day >= today} label={t(by < 0 ? 'notebook.dayBefore' : 'notebook.dayAfter')} style={{ width: 52, height: 52, borderRadius: 18, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center', opacity: by > 0 && book.day >= today ? 0.35 : 1 }}><Icon name={by < 0 ? 'back' : 'chevron'} size={22} flip /></Tap>
  );
  return (
    <Screen header={<Header onBack={goBack} />} footer={<Btn testID="save" phase={phase} disabled={!book.rows.length} title={!book.rows.length ? t('entry.save') : book.complete ? t('notebook.save', { expenses: count('expense', book.rows.length), amount: money(book.total) }) : t('notebook.pickMissing')} onPress={save} />}>
      <Title title={t('notebook.title')} note={t('notebook.note')} />
      <View style={{ flexDirection: 'row', gap: 8, marginTop: 14 }}>
        {arrow(-1)}
        <Tap onPress={() => setCalendar(true)} label={dates.withWeekday(book.day)} testID="notebook-day" style={{ flex: 1, minHeight: 52, borderRadius: 18, backgroundColor: c.surface, alignItems: 'center', justifyContent: 'center' }}><Txt weight="semibold" align="center">{dates.withWeekday(book.day)}</Txt></Tap>
        {arrow(1)}
      </View>
      <View style={{ flexDirection: 'row', gap: 8, alignItems: 'flex-start' }}>
        <View style={{ flex: 1 }}><Field ref={input} testID="line" label={t('notebook.example')} value={line} onChange={change} error={error || undefined} returnKeyType="done" onSubmitEditing={add} /></View>
        <Tap onPress={add} ripple="onPrimary" scale={0.9} label={t('notebook.add')} testID="add-line" style={{ marginTop: 12, width: 66, height: 72, borderRadius: 20, backgroundColor: c.primary, alignItems: 'center', justifyContent: 'center' }}><Icon name="plus" size={26} color="onPrimary" /></Tap>
      </View>
      <NotebookRows rows={book.rows} onKind={setAsking} onRemove={(x) => book.remove(x.id)} onEdit={(x) => { book.remove(x.id); book.setDay(x.on); setLine(`${x.text} ${x.amount}`); input.current?.focus(); }} />
      <CalendarSheet key={String(calendar)} open={calendar} onClose={() => setCalendar(false)} value={book.day} onPick={book.setDay} marked={new Set(book.rows.map((x) => x.on))} />
      <KindSheet open={asking !== null} onClose={() => setAsking(null)} onPick={(id) => { if (asking) book.setKind(asking.id, id); }} />
    </Screen>
  );
}
