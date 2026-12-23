import type { Day } from '@meezan/core/contracts/common/Day';
import { useState } from 'react';
import { View } from 'react-native';
import { cairoToday } from '@/lib/dates/cairoToday';
import { monthDay } from '@/lib/dates/monthDay';
import { monthIndex } from '@/lib/dates/monthIndex';
import { useDates } from '@/lib/dates/useDates';
import type { TextKey } from '@/lib/i18n/types';
import { useLocale } from '@/providers/useLocale';
import { useTheme } from '@/providers/useTheme';
import { BottomSheet } from './BottomSheet';
import { Icon } from './icons/Icon';
import { Tap } from './Tap';
import { Txt } from './Txt';

const WEEK = [6, 0, 1, 2, 3, 4, 5] as const;

interface CalendarSheetProps {
  open: boolean;
  onClose(): void;
  value: Day;
  onPick(day: Day): void;
  /** Days that already have something. */
  marked?: ReadonlySet<Day>;
}

/** A month of days up to today; the week starts on Saturday. */
export function CalendarSheet({ open, onClose, value, onPick, marked }: CalendarSheetProps) {
  const { c } = useTheme();
  const { t } = useLocale();
  const dates = useDates();
  const today = cairoToday();
  const [month, setMonth] = useState(() => monthIndex(value));
  const first = monthDay(month);
  const count = new Date(Date.UTC(Math.floor(month / 12), (month % 12) + 1, 0)).getUTCDate();
  const lead = (new Date(`${first}T00:00:00Z`).getUTCDay() + 1) % 7;
  const step = (by: 1 | -1) => (
    <Tap onPress={() => setMonth(month + by)} disabled={by > 0 && month >= monthIndex(today)} label={t(by < 0 ? 'calendar.before' : 'calendar.after')} style={{ width: 48, height: 48, borderRadius: 24, alignItems: 'center', justifyContent: 'center', opacity: by > 0 && month >= monthIndex(today) ? 0.3 : 1 }}>
      <Icon name={by < 0 ? 'back' : 'chevron'} size={26} flip />
    </Tap>
  );
  return (
    <BottomSheet open={open} onClose={onClose} title={t('calendar.title')}>
      <View style={{ flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between' }}>{step(-1)}<Txt size={21} weight="display">{dates.monthYear(first)}</Txt>{step(1)}</View>
      <View style={{ flexDirection: 'row', flexWrap: 'wrap', marginTop: 6 }}>
        {WEEK.map((d) => <Txt key={d} size={13.5} weight="semibold" color="muted" align="center" maxFontSizeMultiplier={1.1} style={{ width: `${100 / 7}%`, paddingVertical: 6 }}>{t(`weekdayShort.${d}` as TextKey)}</Txt>)}
        {Array.from({ length: lead }, (_, i) => <View key={`x${i}`} style={{ width: `${100 / 7}%` }} />)}
        {Array.from({ length: count }, (_, i) => {
          const day = monthDay(month, i + 1);
          const on = day === value;
          const off = day > today;
          return (
            <View key={day} style={{ width: `${100 / 7}%`, padding: 1.5 }}>
              <Tap onPress={() => { onPick(day); onClose(); }} disabled={off} label={dates.full(day)} state={{ selected: on }} testID={`day-${day}`} style={{ minHeight: 46, borderRadius: 14, alignItems: 'center', justifyContent: 'center', backgroundColor: on ? c.primary : 'transparent', opacity: off ? 0.3 : 1 }}>
                <Txt weight="semibold" align="center" color={on ? 'onPrimary' : 'text'}>{String(i + 1)}</Txt>
                {marked?.has(day) ? <View style={{ position: 'absolute', bottom: 5, width: 6, height: 6, borderRadius: 6, backgroundColor: on ? c.onPrimary : c.positive }} /> : null}
              </Tap>
            </View>
          );
        })}
      </View>
    </BottomSheet>
  );
}
