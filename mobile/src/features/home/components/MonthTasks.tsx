import type { EmergencyPartDto } from '@meezan/core/contracts/money/EmergencyPartDto';
import type { MoneyDivisionDto } from '@meezan/core/contracts/money/MoneyDivisionDto';
import type { MonthTaskDto } from '@meezan/core/contracts/money/MonthTaskDto';
import { useCallback, useState } from 'react';
import { View } from 'react-native';
import { TourSpot } from '@/components/tour/TourSpot';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Txt } from '@/components/ui/Txt';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { EmergencyTask } from './EmergencyTask';
import { LeavingRow } from './LeavingRow';
import { TaskRow } from './TaskRow';

const SHOWN = 4;

const FUND = 'fund';

/** What this month's money still has to do, one row each: the commitments, the emergency fund, and what is left. What is done shows its check, then leaves. */
export function MonthTasks({ division }: { division: MoneyDivisionDto }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const [all, setAll] = useState(false);
  const { tasks, left, isFundFull, isOverHalf } = division;
  // What was already done when the page opened is not shown again.
  const [gone, setGone] = useState<readonly (number | string)[]>(() => [...tasks.filter((x) => x.isDone).map((x) => x.commitmentId), ...(fundDone(division) ? [FUND] : [])]);
  const leave = useCallback((id: number | string) => setGone((old) => (old.includes(id) ? old : [...old, id])), []);
  const part = division.emergency;
  // Overspent, or stopped by the commitments: the line under it says so.
  const emergency = part && (part.moved > 0 || (left >= 0 && !isOverHalf)) ? part : undefined;
  const isFundDone = fundDone(division);
  // Taken back: it is there again, and can leave again.
  const back = gone.filter((id) => (id === FUND ? !isFundDone : tasks.some((x) => x.commitmentId === id && !x.isDone)));
  if (back.length) setGone(gone.filter((id) => !back.includes(id)));
  const rows = tasks.filter((x) => !x.isDone || !gone.includes(x.commitmentId));
  // One line would only repeat the money in hand.
  if (!tasks.length && !emergency && !isFundFull) return null;
  const isDone = tasks.every((x) => x.isDone) && (!emergency || isFundDone) && (tasks.length > 0 || emergency !== undefined);
  const leftTitle = t(left < 0 ? 'division.short' : 'division.left');
  const line = { borderTopWidth: 1, borderTopColor: c.panelLine } as const;
  return (
    <View testID="division" style={{ marginTop: 18 }}><TourSpot name="tasks">
      {isDone ? (
        <View testID="all-done" accessible accessibilityLiveRegion="polite" style={[line, { flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 50 }]}>
          <Icon name="check" size={20} stroke={3} color="figureUp" /><Txt weight="semibold" color="onPanel" style={{ flex: 1 }}>{t('task.allDone')}</Txt>
        </View>
      ) : null}
      {(all ? rows : rows.slice(0, SHOWN)).map((x) => <LeavingTask key={x.commitmentId} task={x} onGone={leave} />)}
      {rows.length > SHOWN ? <View style={line}><LinkBtn testID="all-tasks" color="onPanel" size={16} title={all ? t('task.less') : t('task.all', { n: rows.length })} onPress={() => setAll(!all)} style={{ alignSelf: 'flex-start', marginStart: -6 }} /></View> : null}
      {emergency && !(isFundDone && gone.includes(FUND)) ? <LeavingFund done={isFundDone} part={emergency} onGone={leave} /> : null}
      {isOverHalf ? <Txt testID="over-half" weight="semibold" color="figureDown" style={[line, { paddingVertical: 12 }]}>{t('task.overHalf')}</Txt> : null}
      {tasks.length || emergency ? (
        <View accessible accessibilityLabel={`${leftTitle}: ${money(Math.abs(left))}`} testID="division-left" style={[line, { flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 54 }]}>
          <Txt weight="semibold" color="onPanel" style={{ flex: 1 }}>{leftTitle}</Txt>
          <Txt size={24} weight="display" color={left < 0 ? 'figureDown' : 'onPanel'}>{money(Math.abs(left))}</Txt>
        </View>
      ) : null}
      {isFundFull ? <Txt testID="fund-full" size={16} color="panelMuted" style={tasks.length || emergency ? { marginTop: -4 } : [line, { paddingTop: 12 }]}>{t('task.fundFull')}</Txt> : null}
    </TourSpot></View>
  );
}

const fundDone = ({ emergency }: MoneyDivisionDto) => !!emergency && emergency.amount <= 0 && emergency.moved > 0;

function LeavingTask({ task, onGone }: { task: MonthTaskDto; onGone(id: number): void }) {
  const gone = useCallback(() => onGone(task.commitmentId), [onGone, task.commitmentId]);
  return <LeavingRow done={task.isDone} onGone={gone}><TaskRow task={task} /></LeavingRow>;
}

function LeavingFund({ done, part, onGone }: { done: boolean; part: EmergencyPartDto; onGone(id: string): void }) {
  const gone = useCallback(() => onGone(FUND), [onGone]);
  return <LeavingRow done={done} onGone={gone}><EmergencyTask part={part} /></LeavingRow>;
}
