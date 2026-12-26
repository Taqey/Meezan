const SECTOR_CATEGORY_KEYWORDS = [
  'sector-',
  'قطاع',
  'قطاعي',
  'قطاعية',
  'استهلاكي',
  'عقاري',
  'مالي',
  'صناعي',
  'تكنولوجيا',
  'طروحات',
];

/**
 * Returns true if the fund category slug or display category represents
 * one of Egypt's dedicated sector funds (which currently carry no official Shariah verdict).
 */
export function isSectorFund(categoryOrSlug?: string | null): boolean {
  if (!categoryOrSlug) return false;
  const normalized = categoryOrSlug.trim().toLowerCase();
  if (!normalized) return false;
  if (normalized === 'sector' || normalized.startsWith('sector-')) return true;
  if (normalized.includes('sector')) return true;
  return SECTOR_CATEGORY_KEYWORDS.some((kw) => normalized.includes(kw));
}
