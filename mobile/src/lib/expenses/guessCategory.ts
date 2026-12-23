import type { CategoryDto } from '@meezan/core/contracts/money/CategoryDto';
import { plainText } from './plainText';

/** Finds the subtype a written word means: the exact name first, then its words and synonyms. */
export function guessCategory(text: string, categories: readonly CategoryDto[]): CategoryDto | undefined {
  const q = plainText(text);
  if (!q) return undefined;
  const items = categories.filter((c) => c.parentId !== undefined);
  const names = (c: CategoryDto) => [c.name, ...(c.keywords ?? [])].map(plainText);
  const exact = items.find((c) => names(c).includes(q));
  if (exact) return exact;
  const words = q.split(/\s+/).filter((w) => w.length > 2);
  return items.find((c) => words.some((w) => names(c).some((n) => n.split(/\s+/).includes(w))));
}
