import type { BreakdownSliceDto } from '@meezan/core/contracts/money/BreakdownSliceDto';
import type { StatsDto } from '@meezan/core/contracts/money/StatsDto';
import { cairoToday } from '@/lib/dates/cairoToday';
import { monthDay } from '@/lib/dates/monthDay';
import { monthIndex } from '@/lib/dates/monthIndex';
import type { CategoryBook } from '@/lib/expenses/useCategories';

/** A made-up household: a normal month by item, and how the months differ. */
const MONTH: Record<string, number> = { rent: 7000, cleaning: 350, supermarket: 2600, produce: 950, meat: 1300, bread: 220, coffee: 700, 'eating-out': 1100, delivery: 950, fuel: 1500, taxi: 420, public: 120, cafe: 650, cinema: 250, club: 400, electricity: 450, water: 90, gas: 110, internet: 400, phone: 300, medicine: 250 };
const SEASON = [0.94, 0.9, 1.12, 1.06, 0.97, 1.02, 1.08, 1.1, 1.04, 0.95, 1.05, 0.86];

const amount = (slug: string, base: number, at: number) => (slug === 'rent' ? base : Math.round((base * (SEASON[at] ?? 1)) / 10) * 10);
const total = (at: number) => Object.entries(MONTH).reduce((sum, [slug, base]) => sum + amount(slug, base, at), 0);

export function exampleStats(): StatsDto {
  const now = monthIndex(cairoToday());
  const periods = SEASON.map((_, at) => ({ key: String(at), start: monthDay(now - 11 + at), total: total(at) }));
  return { unit: 'month', average: Math.round(periods.slice(0, -1).reduce((sum, p) => sum + p.total, 0) / 11), periods, compareWith: Math.round(total(10) * 0.93) };
}

export function exampleBreakdown(book: CategoryBook, key: string, parentId?: number): BreakdownSliceDto[] {
  const sums = new Map<number, number>();
  for (const [slug, base] of Object.entries(MONTH)) {
    const item = book.all.find((x) => x.slug === slug && x.parentId !== undefined);
    if (item?.parentId === undefined || (parentId !== undefined && item.parentId !== parentId)) continue;
    const id = parentId === undefined ? item.parentId : item.id;
    sums.set(id, (sums.get(id) ?? 0) + amount(slug, base, Number(key)));
  }
  return [...sums].map(([categoryId, sum]) => ({ categoryId, total: sum, hasChildren: parentId === undefined }));
}
