import meta from '../../data/fund-display-meta.json';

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

