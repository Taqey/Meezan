import type { Day } from '@meezan/core/contracts/common/Day';
import type { Instant } from '@meezan/core/contracts/common/Instant';

/** The day and the 12-hour clock in Cairo at a moment, whatever the phone's own time zone is. */
export function cairoClock(at: Instant): { day: Day; time: string; isMorning: boolean } {
  const parts = new Intl.DateTimeFormat('en-CA', { timeZone: 'Africa/Cairo', year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', hourCycle: 'h23' }).formatToParts(new Date(at));
  const part = (type: string) => parts.find((p) => p.type === type)?.value ?? '';
  const hour = Number(part('hour')) % 24;
  return { day: `${part('year')}-${part('month')}-${part('day')}`, time: `${hour % 12 || 12}:${part('minute')}`, isMorning: hour < 12 };
}
