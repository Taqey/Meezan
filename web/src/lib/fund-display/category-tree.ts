import { classifyFundType } from './type-classifier';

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

