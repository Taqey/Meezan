export interface StartaFundSnapshot {
  slug: string;
  nameAr: string;
  altNameAr?: string;
  nameEn?: string;
  managerAr?: string;
  managerEn?: string;
  latestNav: number | null;
  currency?: string;
  lastNavDate?: string | null;
  return3M?: number | null;
  returnYtd?: number | null;
  return1Y?: number | null;
  return3Y?: number | null;
  return5Y?: number | null;
  logoUrl?: string | null;
}

const AR_STOP_WORDS = new Set(['صندوق', 'استثمار', 'الاستثمار', 'في', 'من', 'ال', 'و', 'ذو', 'ذات']);
const EN_STOP_WORDS = new Set(['fund', 'investment', 'egypt', 'the', 'of', 'for', 'and']);

function normalizeAr(s?: string | null): string {
  if (!s) return '';
  return s
    .replace(/[\u064B-\u065F\u0670]/g, '')
    .replace(/[أإآ]/g, 'ا')
    .replace(/ة/g, 'ه')
    .replace(/ى/g, 'ي')
    .replace(/[^\u0600-\u06FFa-zA-Z0-9\s]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim()
    .toLowerCase();
}

function normalizeEn(s?: string | null): string {
  if (!s) return '';
  return s
    .toLowerCase()
    .replace(/[^a-z0-9\s]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();
}

function tokenizeSignificant(norm: string, isAr: boolean): string[] {
  const stop = isAr ? AR_STOP_WORDS : EN_STOP_WORDS;
  return norm
    .split(' ')
    .map((t) => t.trim())
    .filter((t) => t.length >= 2 && !stop.has(t))
    .map((t) => {
      if (!isAr) return t;
      let normalized = t.startsWith('لل') && t.length >= 4 ? `ال${t.slice(2)}` : t;
      if (normalized.startsWith('ال') && normalized.length >= 4) {
        normalized = normalized.slice(2);
      }
      return normalized;
    })
    .filter((t) => t.length >= 2 && !stop.has(t));
}

/** Reference O(N) implementation: kept as the oracle that the indexed matcher is tested against. */
export function matchStartaFundLinear(
  fund: { slug?: string; nameAr?: string; displayName?: string; nameEn?: string },
  list: StartaFundSnapshot[]
): StartaFundSnapshot | null {
  if (!list || list.length === 0) return null;

  const targetSlug = (fund.slug || '').trim().toLowerCase();
  if (targetSlug) {
    const bySlug = list.find(
      (s) => s.slug.toLowerCase() === targetSlug || s.slug.toLowerCase().endsWith(`-${targetSlug}`)
    );
    if (bySlug) return bySlug;
  }

  const targetArNames = [normalizeAr(fund.displayName), normalizeAr(fund.nameAr)].filter(Boolean);
  const targetEn = normalizeEn(fund.nameEn);

  for (const s of list) {
    const candAr = [normalizeAr(s.nameAr), normalizeAr(s.altNameAr)].filter(Boolean);
    if (targetArNames.some((t) => candAr.includes(t))) return s;
    if (targetEn && normalizeEn(s.nameEn) === targetEn) return s;
  }

  const targetArTokens = new Set(targetArNames.flatMap((t) => tokenizeSignificant(t, true)));
  const targetEnTokens = new Set(tokenizeSignificant(targetEn, false));

  let best: { item: StartaFundSnapshot; score: number } | null = null;
  for (const s of list) {
    const candArTokens = new Set(
      [normalizeAr(s.nameAr), normalizeAr(s.altNameAr)]
        .filter(Boolean)
        .flatMap((t) => tokenizeSignificant(t, true))
    );
    if (targetArTokens.size >= 2 && candArTokens.size >= 2) {
      let inter = 0;
      for (const t of targetArTokens) if (candArTokens.has(t)) inter++;
      const union = targetArTokens.size + candArTokens.size - inter;
      const jaccard = union > 0 ? inter / union : 0;
      if (inter >= 2 && jaccard >= 0.5 && (!best || jaccard > best.score)) {
        best = { item: s, score: jaccard };
      }
    }

    const candEnTokens = new Set(tokenizeSignificant(normalizeEn(s.nameEn), false));
    if (targetEnTokens.size >= 2 && candEnTokens.size >= 2) {
      let inter = 0;
      for (const t of targetEnTokens) if (candEnTokens.has(t)) inter++;
      const union = targetEnTokens.size + candEnTokens.size - inter;
      const jaccard = union > 0 ? inter / union : 0;
      if (inter >= 2 && jaccard >= 0.5 && (!best || jaccard > best.score)) {
        best = { item: s, score: jaccard };
      }
    }
  }

  return best?.item ?? null;
}

type StartaMatchTarget = { slug?: string; nameAr?: string; displayName?: string; nameEn?: string };

export interface StartaMatcher {
  match(fund: StartaMatchTarget): StartaFundSnapshot | null;
}

/**
 * Builds a one-time index over the Starta snapshots so a lookup never re-normalizes every snapshot.
 * Semantics are identical to matchStartaFundLinear (enforced by tests):
 *  1) first snapshot, in list order, whose slug equals the target or ends with `-<target>`;
 *  2) first snapshot whose normalized Arabic or English name equals the target's;
 *  3) best Jaccard token overlap (>= 0.5 and >= 2 shared tokens); strict `>` keeps the earliest on ties.
 */
export function createStartaMatcher(list: StartaFundSnapshot[]): StartaMatcher {
  if (!list || list.length === 0) return { match: () => null };

  const slugFirst = new Map<string, number>();
  const suffixFirst = new Map<string, number>();
  const arFirst = new Map<string, number>();
  const enFirst = new Map<string, number>();
  const arTokens: Array<Set<string>> = [];
  const enTokens: Array<Set<string>> = [];
  const setFirst = (m: Map<string, number>, key: string, index: number) => {
    if (!m.has(key)) m.set(key, index);
  };

  list.forEach((s, i) => {
    const slug = s.slug.toLowerCase();
    setFirst(slugFirst, slug, i);
    for (let p = slug.indexOf('-'); p !== -1; p = slug.indexOf('-', p + 1)) {
      setFirst(suffixFirst, slug.slice(p + 1), i);
    }
    const ar = [normalizeAr(s.nameAr), normalizeAr(s.altNameAr)].filter(Boolean);
    for (const t of ar) setFirst(arFirst, t, i);
    const en = normalizeEn(s.nameEn);
    if (en) setFirst(enFirst, en, i);
    arTokens.push(new Set(ar.flatMap((t) => tokenizeSignificant(t, true))));
    enTokens.push(new Set(tokenizeSignificant(en, false)));
  });

  const minDefined = (...values: Array<number | undefined>): number | undefined => {
    let min: number | undefined;
    for (const v of values) if (v !== undefined && (min === undefined || v < min)) min = v;
    return min;
  };

  const jaccardPass = (
    target: Set<string>,
    candidates: Array<Set<string>>,
    index: number,
    best: { index: number; score: number } | null
  ) => {
    const cand = candidates[index];
    if (target.size >= 2 && cand.size >= 2) {
      let inter = 0;
      for (const t of target) if (cand.has(t)) inter++;
      const union = target.size + cand.size - inter;
      const jaccard = union > 0 ? inter / union : 0;
      if (inter >= 2 && jaccard >= 0.5 && (!best || jaccard > best.score)) {
        return { index, score: jaccard };
      }
    }
    return best;
  };

  return {
    match(fund) {
      const targetSlug = (fund.slug || '').trim().toLowerCase();
      if (targetSlug) {
        const i = minDefined(slugFirst.get(targetSlug), suffixFirst.get(targetSlug));
        if (i !== undefined) return list[i];
      }

      const targetArNames = [normalizeAr(fund.displayName), normalizeAr(fund.nameAr)].filter(Boolean);
      const targetEn = normalizeEn(fund.nameEn);

      const nameHit = minDefined(
        ...targetArNames.map((t) => arFirst.get(t)),
        targetEn ? enFirst.get(targetEn) : undefined
      );
      if (nameHit !== undefined) return list[nameHit];

      const targetArTokens = new Set(targetArNames.flatMap((t) => tokenizeSignificant(t, true)));
      const targetEnTokens = new Set(tokenizeSignificant(targetEn, false));
      if (targetArTokens.size < 2 && targetEnTokens.size < 2) return null;

      let best: { index: number; score: number } | null = null;
      for (let i = 0; i < list.length; i++) {
        best = jaccardPass(targetArTokens, arTokens, i, best);
        best = jaccardPass(targetEnTokens, enTokens, i, best);
      }
      return best ? list[best.index] : null;
    },
  };
}

const startaMatcherCache = new WeakMap<StartaFundSnapshot[], StartaMatcher>();

/**
 * Public matcher. Builds the index once per list instance and reuses it, so every existing caller
 * becomes O(1) per lookup. The list must not be mutated in place after the first call.
 */
export function matchStartaFund(
  fund: StartaMatchTarget,
  list: StartaFundSnapshot[]
): StartaFundSnapshot | null {
  if (!list || list.length === 0) return null;
  let matcher = startaMatcherCache.get(list);
  if (!matcher) {
    matcher = createStartaMatcher(list);
    startaMatcherCache.set(list, matcher);
  }
  return matcher.match(fund);
}

/** Infer basic classification metadata for Starta-only funds not yet in the backend API. */
export function inferStartaFundMeta(s: StartaFundSnapshot): { isIslamic: boolean; typeNameAr: string } {
  const hay = `${s.nameAr || ''} ${s.altNameAr || ''} ${s.nameEn || ''}`;
  const isIslamic = /شريعة|شرعي|إسلام|اسلام|تكافل|البركة|فيصل|مصرف\s*أبوظبي|sharia|islamic|takaful/i.test(hay);
  if (/نقدي|سيولة|money\s*market|cash|youmy|yawmy|yomaty|raseedy|naharda|mazaya/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق نقدي' };
  }
  if (/ذهب|فضة|معادن|gold|silver|precious\s*metal|sabayek|fadda/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق معادن نفيسة' };
  }
  if (/دخل\s*ثابت|استحقاق|سندات|ادخار|فاليو|حالا|معاشي|fixed\s*income|maturity|valu|halan|maashy|cobonat/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق دخل ثابت' };
  }
  if (/متوازن|balanced|tawazon|sanady/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق متوازن' };
  }
  if (/خيري|الرياضة|charitable|sports|ataa/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق خيري' };
  }
  if (/أسهم|فرص|مؤشر|equity|egx|opportunit/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق أسهم' };
  }
  return { isIslamic, typeNameAr: 'صندوق استثماري' };
}

/** Return Starta fund snapshots that do not match any fund in the primary API list. */
export function getUnmatchedStartaFunds<
  T extends { slug?: string; nameAr?: string; displayName?: string; nameEn?: string },
>(apiFunds: T[], startaFunds: StartaFundSnapshot[]): StartaFundSnapshot[] {
  if (!startaFunds || startaFunds.length === 0) return [];
  const matched = new Set<string>();
  for (const f of apiFunds) {
    const m = matchStartaFund(f, startaFunds);
    if (m) matched.add(m.slug);
  }
  return startaFunds.filter((s) => !matched.has(s.slug));
}
