import { classifyFundCategoryPath } from './category-tree';
import { resolveFundShortName } from './entity-metadata';

export interface SimilarFundCandidate {
  id?: number;
  slug: string;
  nameAr?: string | null;
  displayName?: string | null;
  nameEn?: string | null;
  assetManagerName?: string | null;
  assetManagerNameAr?: string | null;
  typeNameAr?: string | null;
  isIslamic?: boolean;
  return1Y?: number | null;
  returnYtd?: number | null;
  currentPrice?: number | null;
  latestNav?: number | null;
  logoUrl?: string | null;
}

/** Select up to `limit` similar funds, prioritizing API similarFunds then scoring candidates by category + Shariah + YTD return. */
export function selectSimilarFunds<T extends SimilarFundCandidate>(
  current: {
    slug?: string | null;
    typeNameAr?: string | null;
    nameAr?: string | null;
    displayName?: string | null;
    nameEn?: string | null;
    isIslamic?: boolean;
  },
  apiSimilar: T[] | null | undefined,
  candidates: T[],
  limit = 4
): T[] {
  const currentSlug = (current.slug || '').trim().toLowerCase();
  const currentShort = resolveFundShortName({
    slug: current.slug ?? undefined,
    displayName: current.displayName,
    nameAr: current.nameAr,
  })
    .trim()
    .toLowerCase();
  const seenSlugs = new Set<string>(currentSlug ? [currentSlug] : []);
  const seenNames = new Set<string>(currentShort ? [currentShort] : []);
  const result: T[] = [];

  const isDuplicate = (item: T): boolean => {
    const slugKey = (item.slug || '').trim().toLowerCase();
    if (!slugKey || seenSlugs.has(slugKey)) return true;
    const shortKey = resolveFundShortName(item).trim().toLowerCase();
    if (shortKey && seenNames.has(shortKey)) return true;
    return false;
  };

  const markSeen = (item: T) => {
    const slugKey = (item.slug || '').trim().toLowerCase();
    if (slugKey) seenSlugs.add(slugKey);
    const shortKey = resolveFundShortName(item).trim().toLowerCase();
    if (shortKey) seenNames.add(shortKey);
  };

  for (const item of apiSimilar ?? []) {
    if (isDuplicate(item)) continue;
    markSeen(item);
    result.push(item);
    if (result.length >= limit) return result;
  }

  const currentPath = classifyFundCategoryPath(current);
  const currentTop = currentPath[0];
  const currentLeaf = currentPath[currentPath.length - 1];

  const scored = candidates
    .filter((c) => !isDuplicate(c))
    .map((c) => {
      const path = classifyFundCategoryPath(c);
      const leaf = path[path.length - 1];
      let score = 0;
      if (leaf === currentLeaf) score += 4;
      if (path[0] === currentTop) score += 2;
      if (current.isIslamic !== undefined && c.isIslamic === current.isIslamic) score += 2;
      const ret = c.returnYtd ?? c.return1Y ?? -999;
      return { item: c, score, ret };
    })
    .sort((a, b) => (b.score - a.score) || (b.ret - a.ret));

  for (const entry of scored) {
    if (isDuplicate(entry.item)) continue;
    markSeen(entry.item);
    result.push(entry.item);
    if (result.length >= limit) break;
  }

  return result;
}
