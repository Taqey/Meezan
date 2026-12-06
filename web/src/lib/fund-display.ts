import meta from '../data/fund-display-meta.json';

interface FundDisplayEntry {
  shortName: string;
  bankIds: string[];
  bankLabel: string | null;
  managerKey: string;
  logoPath: string | null;
}

export interface EntityFilterOption {
  id: string;
  label: string;
  logoPath: string | null;
  count: number;
}

export type FundEntitySelection = {
  kind: 'bank' | 'manager';
  id: string;
} | null;

const FUND_META = meta.funds as Record<string, FundDisplayEntry>;
const BANK_OPTIONS = meta.banks as EntityFilterOption[];
const MANAGER_OPTIONS = meta.managers as EntityFilterOption[];
const DROPPED_STARTA_SET = new Set<string>(meta.droppedStartaDuplicates);

const AVAILABLE_MANAGER_LOGOS = new Set<string>([
  'aaib',
  'acumen',
  'aem',
  'al-ahly',
  'alpha',
  'aspire',
  'azimut',
  'beltone',
  'bfi',
  'bokra',
  'cfh',
  'ci-capital',
  'efg-hermes',
  'granite',
  'hc',
  'mubasher',
  'naeem',
  'nbk',
  'ni-capital',
  'pharos',
  'prime',
  'sigma',
  'target',
  'thndr',
  'zaldi',
]);

function normalizeManagerKey(rawName?: string | null): string | null {
  const s = (rawName || '').toLowerCase().trim();
  if (!s || s === 'غير محدد') return null;
  if (s.includes('سي آي') || s.includes('سي آى') || s.includes('ci ')) return 'ci-capital';
  if (s.includes('هيرمس') || s.includes('hermes') || s.includes('efg')) return 'efg-hermes';
  if (s.includes('بلتون') || s.includes('beltone')) return 'beltone';
  if (s.includes('العربي الإفريقي') || s.includes('العربي الافريقي') || s.includes('aaib')) return 'aaib';
  if (s.includes('الاهلي') || s.includes('الأهلي') || s.includes('ahly')) return 'al-ahly';
  if (s.includes('ازيموت') || s.includes('أزيموت') || s.includes('azimut')) return 'azimut';
  if (s.includes('مباشر') || s.includes('mubasher')) return 'mubasher';
  if (s.includes('برايم') || s.includes('prime')) return 'prime';
  if (s.includes('كابيتال') && (s.includes('إن') || s.includes('ان') || s.includes('ni'))) return 'ni-capital';
  if (s.includes('اتش س') || s.includes('إتش س') || s.includes('hc')) return 'hc';
  if (s.includes('الوطني مصر') || s.includes('nbk')) return 'nbk';
  if (s.includes('سي إف إتش') || s.includes('cfh')) return 'cfh';
  if (s.includes('زالدي') || s.includes('zaldi')) return 'zaldi';
  if (s.includes('بي إف أي') || s.includes('bfi')) return 'bfi';
  if (s.includes('النعيم') || s.includes('naeem')) return 'naeem';
  if (s.includes('جرانيت') || s.includes('granite')) return 'granite';
  if (s.includes('ألفا') || s.includes('alpha')) return 'alpha';
  if (s.includes('اسباير') || s.includes('aspire')) return 'aspire';
  if (s.includes('فاروس') || s.includes('pharos')) return 'pharos';
  if (s.includes('ايه اي ام') || s.includes('aem')) return 'aem';
  if (s.includes('سيجما') || s.includes('sigma')) return 'sigma';
  if (s.includes('أكيومن') || s.includes('acumen')) return 'acumen';
  if (s.includes('تارجت') || s.includes('target')) return 'target';
  if (s.includes('ثاندر') || s.includes('thndr')) return 'thndr';
  if (s.includes('بكرة') || s.includes('bokra')) return 'bokra';
  return null;
}

/** Resolve the approved uniform Arabic short name for a fund. */
export function resolveFundShortName(fund: {
  slug?: string;
  displayName?: string | null;
  nameAr?: string | null;
}): string {
  const entry = fund.slug ? FUND_META[fund.slug] : undefined;
  if (entry?.shortName) return entry.shortName;
  return fund.displayName || fund.nameAr || '';
}

/** Resolve the local bank, dual-bank, kenz, or unified asset manager logo path. */
export function resolveFundLogo(fund: {
  slug?: string;
  assetManagerName?: string | null;
  assetManagerNameAr?: string | null;
  logoUrl?: string | null;
}): string | null {
  const entry = fund.slug ? FUND_META[fund.slug] : undefined;
  if (entry) return entry.logoPath;

  const managerKey = normalizeManagerKey(fund.assetManagerNameAr || fund.assetManagerName);
  if (managerKey && AVAILABLE_MANAGER_LOGOS.has(managerKey)) {
    return `/logos/managers/${managerKey}.png`;
  }

  if (fund.logoUrl && !fund.logoUrl.includes('supabase.co')) {
    return fund.logoUrl;
  }
  return null;
}

/** Return the list of partner bank IDs for a fund (empty if non-bank fund). */
export function resolveFundBankIds(slug?: string): string[] {
  if (!slug) return [];
  return FUND_META[slug]?.bankIds ?? [];
}

/** Return the formatted bank label for a fund, or null if not bank-affiliated. */
export function resolveFundBankLabel(slug?: string): string | null {
  if (!slug) return null;
  return FUND_META[slug]?.bankLabel ?? null;
}

/** Check whether a fund belongs to the selected bank filter (supports joint-bank funds). */
export function matchesBankFilter(slug: string | undefined, bankId: string): boolean {
  if (!bankId) return true;
  if (!slug) return false;
  return resolveFundBankIds(slug).includes(bankId);
}

/** Check whether a Starta-only slug is a confirmed duplicate of an API fund. */
export function isDroppedStartaDuplicate(slug?: string): boolean {
  if (!slug) return false;
  return DROPPED_STARTA_SET.has(slug);
}

/** Return the list of bank filter options sorted from largest to smallest fund count. */
export function getBankFilterOptions(): EntityFilterOption[] {
  return [...BANK_OPTIONS].sort((a, b) => (b.count - a.count) || a.label.localeCompare(b.label, 'ar'));
}

/** Return the list of asset management company filter options sorted from largest to smallest fund count. */
export function getManagerFilterOptions(): EntityFilterOption[] {
  return [...MANAGER_OPTIONS].sort((a, b) => (b.count - a.count) || a.label.localeCompare(b.label, 'ar'));
}

/** Check whether a fund matches a bank or asset manager entity filter. */
export function matchesEntityFilter(
  fund: { slug?: string; assetManagerName?: string | null; assetManagerNameAr?: string | null },
  selection: FundEntitySelection
): boolean {
  if (!selection) return true;
  if (selection.kind === 'bank') {
    return matchesBankFilter(fund.slug, selection.id);
  }
  const entry = fund.slug ? FUND_META[fund.slug] : undefined;
  const managerKey = entry?.managerKey || normalizeManagerKey(fund.assetManagerNameAr || fund.assetManagerName);
  return managerKey === selection.id;
}

/** Resolve the displayed/sorted return for a fund without mixing 1Y and YTD metrics. */
export function resolveFundReturn(
  fund: { return1Y?: number | null },
  matched: { return1Y?: number | null; returnYtd?: number | null } | null,
  metric: '1Y' | 'YTD'
): number | null {
  if (metric === 'YTD') {
    return matched?.returnYtd ?? null;
  }
  return matched?.return1Y ?? fund.return1Y ?? null;
}

/** Resolve the YTD return with 1Y fallback for "العام الحالي" display and sorting. */
export function resolveFundYtdReturn(
  fund: { return1Y?: number | null },
  matched: { returnYtd?: number | null; return1Y?: number | null } | null
): number | null {
  return matched?.returnYtd ?? matched?.return1Y ?? fund.return1Y ?? null;
}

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

export type FundCategoryNodeId =
  | 'equity'
  | 'equity-active'
  | 'equity-index'
  | 'equity-sector'
  | 'index-egx30'
  | 'index-egx33'
  | 'index-egx35'
  | 'index-egx70'
  | 'index-egx100'
  | 'index-esg'
  | 'sector-financial'
  | 'sector-real-estate'
  | 'sector-consumer'
  | 'sector-industrial'
  | 'sector-technology'
  | 'sector-exporters'
  | 'money-market'
  | 'fixed-income'
  | 'fixed-income-egp'
  | 'fixed-income-usd'
  | 'fixed-income-eur'
  | 'balanced'
  | 'metals'
  | 'gold'
  | 'silver'
  | 'capital-preservation'
  | 'charitable'
  | 'other';

export interface FundCategoryTreeNode {
  id: FundCategoryNodeId;
  label: string;
  count: number;
  pct: number;
  children: FundCategoryTreeNode[];
}

const CATEGORY_NODE_LABELS: Record<FundCategoryNodeId, string> = {
  equity: 'صناديق الأسهم',
  'equity-active': 'أسهم نشطة',
  'equity-index': 'صناديق المؤشرات',
  'equity-sector': 'صناديق القطاعات',
  'index-egx30': 'مؤشر EGX30',
  'index-egx33': 'مؤشر EGX33 الشريعة',
  'index-egx35': 'مؤشر EGX35 LV',
  'index-egx70': 'مؤشر EGX70',
  'index-egx100': 'مؤشر EGX100',
  'index-esg': 'مؤشر ESG للاستدامة',
  'sector-financial': 'القطاع المالي',
  'sector-real-estate': 'القطاع العقاري',
  'sector-consumer': 'القطاع الاستهلاكي',
  'sector-industrial': 'القطاع الصناعي',
  'sector-technology': 'القطاع التكنولوجي',
  'sector-exporters': 'قطاع التصدير',
  'money-market': 'صناديق السوق النقدي',
  'fixed-income': 'صناديق الدخل الثابت',
  'fixed-income-egp': 'دخل ثابت (جنيه)',
  'fixed-income-usd': 'دخل ثابت (دولار)',
  'fixed-income-eur': 'دخل ثابت (يورو)',
  balanced: 'الصناديق المتوازنة',
  metals: 'صناديق المعادن',
  gold: 'صناديق الذهب',
  silver: 'صناديق الفضة',
  'capital-preservation': 'الحفاظ على رأس المال',
  charitable: 'الصناديق الخيرية',
  other: 'صناديق أخرى',
};

const CATEGORY_CHILDREN: Partial<Record<FundCategoryNodeId, FundCategoryNodeId[]>> = {
  equity: ['equity-active', 'equity-index', 'equity-sector'],
  'equity-index': [
    'index-egx30',
    'index-egx33',
    'index-egx35',
    'index-egx70',
    'index-egx100',
    'index-esg',
  ],
  'equity-sector': [
    'sector-financial',
    'sector-real-estate',
    'sector-consumer',
    'sector-industrial',
    'sector-technology',
    'sector-exporters',
  ],
  'fixed-income': ['fixed-income-egp', 'fixed-income-usd', 'fixed-income-eur'],
  metals: ['gold', 'silver'],
};

const TOP_LEVEL_CATEGORY_IDS: FundCategoryNodeId[] = [
  'equity',
  'money-market',
  'fixed-income',
  'balanced',
  'metals',
  'capital-preservation',
  'charitable',
  'other',
];

export function getFundCategoryLabel(id: FundCategoryNodeId): string {
  return CATEGORY_NODE_LABELS[id];
}

/** Classify a fund into its full hierarchical category path from root to leaf. */
export function classifyFundCategoryPath(fund: {
  slug?: string | null;
  typeNameAr?: string | null;
  nameAr?: string | null;
  displayName?: string | null;
  nameEn?: string | null;
}): FundCategoryNodeId[] {
  const base = classifyFundType(fund);
  const hay = `${fund.slug || ''} ${fund.nameAr || ''} ${fund.displayName || ''} ${fund.nameEn || ''} ${fund.typeNameAr || ''}`.toLowerCase();

  if (base === 'gold') return ['metals', 'gold'];
  if (base === 'silver') return ['metals', 'silver'];
  if (base === 'fixed-income') return ['fixed-income', 'fixed-income-egp'];
  if (base === 'fixed-income-usd') return ['fixed-income', 'fixed-income-usd'];
  if (base === 'fixed-income-eur') return ['fixed-income', 'fixed-income-eur'];
  if (base === 'money-market') return ['money-market'];
  if (base === 'balanced') return ['balanced'];
  if (base === 'capital-preservation') return ['capital-preservation'];
  if (base === 'charitable') return ['charitable'];

  if (base === 'equity') {
    if (/egx\s*[-_]?30|إيجي\s*إكس\s*30|ايجي\s*اكس\s*30/.test(hay)) {
      return ['equity', 'equity-index', 'index-egx30'];
    }
    if (/egx\s*[-_]?33|مؤشر\s*الشريعة|لأسهم\s*الشريعة|لاسهم\s*الشريعة|شريعة\s*إكويتي|وفرة|wafra|كنز\s*شريعة|kenz-egx33|islamic-equity/.test(hay)) {
      return ['equity', 'equity-index', 'index-egx33'];
    }
    if (/egx\s*[-_]?35|b-?35|az-lv|منخفضة\s*التقلبات/.test(hay)) {
      return ['equity', 'equity-index', 'index-egx35'];
    }
    if (/egx\s*[-_]?70|سهمي\s*70|sahmy-70|b-?70/.test(hay)) {
      return ['equity', 'equity-index', 'index-egx70'];
    }
    if (/egx\s*[-_]?100|مية\s*مية|مائة|meya-100|meya-meya/.test(hay)) {
      return ['equity', 'equity-index', 'index-egx100'];
    }
    if (/esg|استدامة|sustainability/.test(hay)) {
      return ['equity', 'equity-index', 'index-esg'];
    }

    if (/القطاعات\s*المالية|القطاع\s*المالي|قطاع\s*مالي|مال\s*ومدفوعات\s*رقمية|financial\s*sector|fintech-sectoral/.test(hay)) {
      return ['equity', 'equity-sector', 'sector-financial'];
    }
    if (/تصدير|exporters/.test(hay)) {
      return ['equity', 'equity-sector', 'sector-exporters'];
    }
    if (/العقاري|عقارات|عقاري|real\s*estate/.test(hay)) {
      return ['equity', 'equity-sector', 'sector-real-estate'];
    }
    if (/الاستهلاكي|استهلاكي|استهلاكى|consumer/.test(hay)) {
      return ['equity', 'equity-sector', 'sector-consumer'];
    }
    if (/الصناعي|صناعي|industrial/.test(hay)) {
      return ['equity', 'equity-sector', 'sector-industrial'];
    }
    if (/التكنولوجيا|تكنولوجي|تقنية|technology|telecom-it|\btech\b/.test(hay)) {
      return ['equity', 'equity-sector', 'sector-technology'];
    }

    return ['equity', 'equity-active'];
  }

  return ['other'];
}

/** Build a descending hierarchical tree of fund categories with sibling-relative bar percentages. */
export function buildFundCategoryTree(
  funds: Array<{
    slug?: string | null;
    typeNameAr?: string | null;
    nameAr?: string | null;
    displayName?: string | null;
    nameEn?: string | null;
  }>
): FundCategoryTreeNode[] {
  const counts = new Map<FundCategoryNodeId, number>();
  for (const f of funds) {
    const path = classifyFundCategoryPath(f);
    for (const id of path) {
      counts.set(id, (counts.get(id) ?? 0) + 1);
    }
  }

  const buildLevel = (ids: FundCategoryNodeId[]): FundCategoryTreeNode[] => {
    const nonEmpty = ids
      .map((id) => ({ id, count: counts.get(id) ?? 0 }))
      .filter((x) => x.count > 0)
      .sort((a, b) => (b.count - a.count) || CATEGORY_NODE_LABELS[a.id].localeCompare(CATEGORY_NODE_LABELS[b.id], 'ar'));

    const maxCount = nonEmpty[0]?.count ?? 1;
    return nonEmpty.map((item) => ({
      id: item.id,
      label: CATEGORY_NODE_LABELS[item.id],
      count: item.count,
      pct: Math.max(4, Math.round((item.count / maxCount) * 100)),
      children: CATEGORY_CHILDREN[item.id] ? buildLevel(CATEGORY_CHILDREN[item.id]!) : [],
    }));
  };

  return buildLevel(TOP_LEVEL_CATEGORY_IDS);
}

/** Check whether a fund matches any selected category node (including parent categories). */
export function matchesFundCategoryIds(
  fund: {
    slug?: string | null;
    typeNameAr?: string | null;
    nameAr?: string | null;
    displayName?: string | null;
    nameEn?: string | null;
  },
  selectedIds: FundCategoryNodeId[]
): boolean {
  if (selectedIds.length === 0) return true;
  const path = classifyFundCategoryPath(fund);
  return path.some((id) => selectedIds.includes(id));
}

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
