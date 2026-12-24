import type { BreakdownSliceDto } from '@meezan/core/contracts/money/BreakdownSliceDto';
import type { CategoryBook } from '@/lib/expenses/useCategories';
import type { Palette } from '@/lib/theme/palette';
import { mix } from '@/lib/theme/mix';

export interface SpendingSlice {
  key: string;
  /** Missing for "the rest". */
  id?: number;
  name: string;
  value: number;
  color: string;
  opens: boolean;
}

/** Four categories keep their own colour. Red and green are left out because they mean more and less. */
const OWN: Record<string, keyof Palette> = { home: 'pie1', food: 'pie2', transport: 'pie3', outings: 'pie4' };
export const REST = 'rest';

const shades = (base: string, back: string, at: number, count: number) => (count < 2 ? base : mix(base, back, 1 - (0.55 * at) / (count - 1)));

/** What the donut shows at this depth: the big four and the rest, inside the rest, or inside one category. */
export function spendingSlices(list: readonly BreakdownSliceDto[], path: readonly string[], book: CategoryBook, c: Palette, restName: string): SpendingSlice[] {
  const slug = (id: number) => book.byId(id)?.slug ?? '';
  const slice = (x: BreakdownSliceDto, color: string): SpendingSlice => ({ key: String(x.categoryId), id: x.categoryId, name: book.byId(x.categoryId)?.name ?? '', value: x.total, color, opens: x.hasChildren });
  const sorted = list.filter((x) => x.total > 0).sort((a, b) => b.total - a.total);
  const last = path[path.length - 1];
  if (last === undefined) {
    const big = sorted.filter((x) => slug(x.categoryId) in OWN).map((x) => slice(x, c[OWN[slug(x.categoryId)] ?? 'pie6']));
    const rest = sorted.filter((x) => !(slug(x.categoryId) in OWN)).reduce((sum, x) => sum + x.total, 0);
    return rest > 0 ? [...big, { key: REST, name: restName, value: rest, color: c.pie5, opens: true }] : big;
  }
  if (last === REST) {
    const small = sorted.filter((x) => !(slug(x.categoryId) in OWN));
    return small.map((x, i) => slice(x, shades(c.pie6, c.surface, i, small.length)));
  }
  const base = c[OWN[slug(Number(last))] ?? 'pie6'];
  return sorted.map((x, i) => slice(x, shades(base, c.surface, i, sorted.length)));
}
