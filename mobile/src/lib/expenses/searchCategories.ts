import type { CategoryDto } from '@meezan/core/contracts/money/CategoryDto';
import { guessCategory } from './guessCategory';
import { plainText } from './plainText';

const MOST = 8;

/** Subtypes by their own name, their category's name or a synonym. The best guess comes first. */
export function searchCategories(text: string, categories: readonly CategoryDto[]): CategoryDto[] {
  const q = plainText(text).replace(/\s/g, '');
  if (!q) return [];
  const names = new Map(categories.map((c) => [c.id, plainText(c.name).replace(/\s/g, '')]));
  const guess = guessCategory(text, categories);
  const found = categories.filter((c) => c.parentId !== undefined && c !== guess && [names.get(c.id), names.get(c.parentId), ...(c.keywords ?? []).map((k) => plainText(k).replace(/\s/g, ''))].some((n) => n?.includes(q)));
  return (guess ? [guess, ...found] : found).slice(0, MOST);
}
