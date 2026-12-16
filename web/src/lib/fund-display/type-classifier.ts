export type FundTypeId =
  | 'equity'
  | 'money-market'
  | 'fixed-income'
  | 'balanced'
  | 'gold'
  | 'fixed-income-usd'
  | 'capital-preservation'
  | 'fixed-income-eur'
  | 'silver'
  | 'charitable'
  | 'other';

export interface FundTypeStat {
  id: FundTypeId;
  label: string;
  count: number;
  pct: number;
}

const FUND_TYPE_LABELS: Record<FundTypeId, string> = {
  equity: 'صناديق الأسهم',
  'money-market': 'صناديق السوق النقدي',
  'fixed-income': 'صناديق الدخل الثابت',
  balanced: 'الصناديق المتوازنة',
  gold: 'صناديق الذهب',
  'fixed-income-usd': 'دخل ثابت بالدولار',
  'capital-preservation': 'الحفاظ على رأس المال',
  'fixed-income-eur': 'دخل ثابت باليورو',
  silver: 'صناديق الفضة',
  charitable: 'الصناديق الخيرية',
  other: 'صناديق أخرى',
};

/** Classify an API or Starta fund into a canonical FundTypeId. */
export function classifyFundType(fund: {
  typeNameAr?: string | null;
  nameAr?: string | null;
  nameEn?: string | null;
}): FundTypeId {
  const t = (fund.typeNameAr || '').trim();
  const hay = `${t} ${fund.nameAr || ''} ${fund.nameEn || ''}`.toLowerCase();

  if (t.includes('دولار') && t.includes('دخل ثابت')) return 'fixed-income-usd';
  if (t.includes('يورو') && t.includes('دخل ثابت')) return 'fixed-income-eur';
  if (t.includes('دخل ثابت')) return 'fixed-income';
  if (t.includes('سوق نقدي') || t.includes('نقدي')) return 'money-market';
  if (t.includes('أسهم') || t.includes('اسهم')) return 'equity';
  if (t.includes('متوازن')) return 'balanced';
  if (t.includes('الحفاظ على رأس المال') || t.includes('حماية رأس المال')) return 'capital-preservation';
  if (t.includes('فضة')) return 'silver';
  if (t.includes('ذهب')) return 'gold';
  if (t.includes('خيري')) return 'charitable';

  if (t.includes('معادن')) {
    if (/فضة|silver|fadda/i.test(hay)) return 'silver';
    return 'gold';
  }

  if (/فضة|silver|fadda/i.test(hay)) return 'silver';
  if (/ذهب|gold|sabayek|bullion/i.test(hay)) return 'gold';
  if (/خيري|charitable|sports|ataa|ولادنا/i.test(hay)) return 'charitable';
  if (/حماية رأس المال|الحفاظ على رأس المال/i.test(hay)) return 'capital-preservation';
  if (/دخل\s*ثابت|fixed\s*income|سندات|استحقاق/i.test(hay)) {
    if (/دولار|usd/i.test(hay)) return 'fixed-income-usd';
    if (/يورو|eur/i.test(hay)) return 'fixed-income-eur';
    return 'fixed-income';
  }
  if (/نقدي|سيولة|money\s*market/i.test(hay)) return 'money-market';
  if (/متوازن|balanced/i.test(hay)) return 'balanced';
  if (/أسهم|اسهم|equity/i.test(hay)) return 'equity';
  return 'other';
}

/** Build descending FundTypeStat rows with proportional percentages for the bar-graph filter. */
export function buildFundTypeStats(
  funds: Array<{ typeNameAr?: string | null; nameAr?: string | null; nameEn?: string | null }>
): FundTypeStat[] {
  const counts = new Map<FundTypeId, number>();
  for (const f of funds) {
    const id = classifyFundType(f);
    counts.set(id, (counts.get(id) ?? 0) + 1);
  }
  const rows = Array.from(counts.entries())
    .map(([id, count]) => ({ id, label: FUND_TYPE_LABELS[id], count }))
    .sort((a, b) => (b.count - a.count) || a.label.localeCompare(b.label, 'ar'));
  const maxCount = rows[0]?.count ?? 1;
  return rows.map((r) => ({
    ...r,
    pct: Math.max(4, Math.round((r.count / maxCount) * 100)),
  }));
}

/** Check whether a fund matches the selected multi-select FundTypeId filters. */
export function matchesFundTypes(
  fund: { typeNameAr?: string | null; nameAr?: string | null; nameEn?: string | null },
  selectedTypes: FundTypeId[]
): boolean {
  if (selectedTypes.length === 0) return true;
  return selectedTypes.includes(classifyFundType(fund));
}

export function getFundTypeLabel(id: FundTypeId): string {
  return FUND_TYPE_LABELS[id];
}

