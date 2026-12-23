import type { CategoryDto } from '@meezan/core/contracts/money/CategoryDto';
import type { Lang } from '@meezan/core/contracts/common/Lang';
import { categoryTree } from './data/categoryTree';

/** Parents are 1 to 11; the items of parent p are p × 100 + 1 and on. */
export function categories(lang: Lang): CategoryDto[] {
  return categoryTree.flatMap(({ slug, items, ...name }, p) => [
    { id: p + 1, slug, name: name[lang], isEssential: false },
    ...items.map(([s, ar, en, essential, words], i): CategoryDto => ({ id: (p + 1) * 100 + i + 1, parentId: p + 1, slug: s, name: lang === 'ar' ? ar : en, isEssential: essential === 1, keywords: [ar, en, ...(words?.split(' ') ?? [])] })),
  ]);
}

const all = categories('en');
const essential = new Set(all.filter((x) => x.isEssential).map((x) => x.id));

export const categoryId = (slug: string): number => all.find((x) => x.slug === slug && x.parentId !== undefined)?.id ?? 1101;
export const isEssential = (id: number): boolean => essential.has(id);
export const parentOf = (id: number): number => (id > 100 ? Math.floor(id / 100) : id);
