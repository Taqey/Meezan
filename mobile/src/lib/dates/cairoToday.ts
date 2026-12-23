import type { Day } from '@meezan/core/contracts/common/Day';

let cached: { at: number; day: Day } | null = null;

/** Today in Cairo as YYYY-MM-DD, whatever the phone's own time zone is. */
export function cairoToday(): Day {
  const now = Date.now();
  if (cached && now - cached.at < 30_000) return cached.day;
  const parts = new Intl.DateTimeFormat('en-CA', { timeZone: 'Africa/Cairo', year: 'numeric', month: '2-digit', day: '2-digit' }).formatToParts(new Date(now));
  const part = (type: string) => parts.find((p) => p.type === type)?.value ?? '';
  const day = `${part('year')}-${part('month')}-${part('day')}`;
  cached = { at: now, day };
  return day;
}
