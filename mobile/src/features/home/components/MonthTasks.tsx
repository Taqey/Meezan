import type { MoneyDivisionDto } from '@meezan/core/contracts/money/MoneyDivisionDto';
import { useState } from 'react';
import { View } from 'react-native';
import { Icon } from '@/components/ui/icons/Icon';
import { LinkBtn } from '@/components/ui/LinkBtn';
import { Txt } from '@/components/ui/Txt';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { EmergencyTask } from './EmergencyTask';
import { TaskRow } from './TaskRow';

const SHOWN = 4;

/** What this month's money has to do, one row each: the commitments, the emergency fund, and what is left for the month. */
export function MonthTasks({ division }: { division: MoneyDivisionDto }) {
  const { c } = useTheme();
  const { t } = useLocale();
  const money = useMoney();
  const [all, setAll] = useState(false);
  const { tasks, left, isFundFull, isOverHalf } = division;
  const part = division.emergency;
  // Overspent, or stopped by the commitments: the line under it says so.
  const emergency = part && (part.moved > 0 || (left >= 0 && !isOverHalf)) ? part : undefined;
  // One line would only repeat the money in hand.
  if (!tasks.length && !emergency && !isFundFull) return null;
  const isDone = tasks.every((x) => x.isDone) && (!emergency || (emergency.amount <= 0 && emergency.moved > 0)) && (tasks.length > 0 || emergency !== undefined);
  const leftTitle = t(left < 0 ? 'division.short' : 'division.left');
  const line = { borderTopWidth: 1, borderTopColor: c.panelLine } as const;
  return (
    <View testID="division" style={{ marginTop: 18 }}>
      {isDone ? (
        <View testID="all-done" accessible accessibilityLiveRegion="polite" style={[line, { flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 50 }]}>
          <Icon name="check" size={20} stroke={3} color="figureUp" /><Txt weight="semibold" color="onPanel" style={{ flex: 1 }}>{t('task.allDone')}</Txt>
        </View>
      ) : null}
      {(all ? tasks : tasks.slice(0, SHOWN)).map((x) => <TaskRow key={x.commitmentId} task={x} />)}
      {tasks.length > SHOWN ? <View style={line}><LinkBtn testID="all-tasks" color="onPanel" size={16} title={all ? t('task.less') : t('task.all', { n: tasks.length })} onPress={() => setAll(!all)} style={{ alignSelf: 'flex-start', marginStart: -6 }} /></View> : null}
      {emergency ? <EmergencyTask part={emergency} /> : null}
      {isOverHalf ? <Txt testID="over-half" weight="semibold" color="figureDown" style={[line, { paddingVertical: 12 }]}>{t('task.overHalf')}</Txt> : null}
      {tasks.length || emergency ? (
        <View accessible accessibilityLabel={`${leftTitle}: ${money(Math.abs(left))}`} testID="division-left" style={[line, { flexDirection: 'row', alignItems: 'center', gap: 10, minHeight: 54 }]}>
          <Txt weight="semibold" color="onPanel" style={{ flex: 1 }}>{leftTitle}</Txt>
          <Txt size={24} weight="display" color={left < 0 ? 'figureDown' : 'onPanel'}>{money(Math.abs(left))}</Txt>
        </View>
      ) : null}
      {isFundFull ? <Txt testID="fund-full" size={16} color="panelMuted" style={tasks.length || emergency ? { marginTop: -4 } : [line, { paddingTop: 12 }]}>{t('task.fundFull')}</Txt> : null}
    </View>
  );
}
