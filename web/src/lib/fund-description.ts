export type FundRangeKey = '1W' | '1M' | '3M' | '6M' | 'YTD' | '1Y' | '3Y' | '5Y';

export interface FundPricePoint {
  date: string;
  price: number;
}

export interface FundAllocationItem {
  label: string;
  rangeText: string;
  maxPct: number;
  minPct?: number;
  note?: string;
  color: string;
}

export interface ParsedFundDescription {
  introParagraphs: string[];
  allocations: FundAllocationItem[];
  otherBullets: string[];
}

const ALLOCATION_COLORS = ['#10b981', '#38bdf8', '#d4a14a', '#8b5cf6', '#f43f5e', '#14b8a6'];

export function parseFundDescription(raw?: string | null): ParsedFundDescription {
  if (!raw || !raw.trim()) {
    return { introParagraphs: [], allocations: [], otherBullets: [] };
  }

  const normalized = raw
    .replace(/\r\n/g, '\n')
    .replace(/(حدود التوزيع الاستثماري\s*:?)/g, '\n$1\n')
    .replace(/\s+-\s+(?=[^\n]*?:)/g, '\n- ');

  const lines = normalized
    .split('\n')
    .map((l) => l.trim())
    .filter(Boolean);

  const introParagraphs: string[] = [];
  const allocations: FundAllocationItem[] = [];
  const otherBullets: string[] = [];

  for (const line of lines) {
    if (/^حدود التوزيع الاستثماري\s*:?$/i.test(line)) continue;

    const cleanLine = line.replace(/^[-•*]\s*/, '').trim();
    const isBullet = /^[-•*]/.test(line);

    const pctMatches = Array.from(cleanLine.matchAll(/([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%/g));
    const colonIdx = cleanLine.indexOf(':');

    if (pctMatches.length > 0 && colonIdx > 1 && colonIdx < 80) {
      const label = cleanLine.slice(0, colonIdx).trim();
      const rest = cleanLine.slice(colonIdx + 1).trim();

      const nums = pctMatches.map((m) => Number(m[2])).filter((n) => Number.isFinite(n) && n <= 100);
      if (nums.length > 0) {
        const minPct = nums.length >= 2 ? Math.min(...nums) : undefined;
        const maxPct = Math.max(...nums);
        const rangeMatch = rest.match(/^[^،.]+/);
        const rangeText = rangeMatch ? rangeMatch[0].trim() : `${maxPct}%`;
        const note =
          rangeMatch && rest.length > rangeMatch[0].length
            ? rest.slice(rangeMatch[0].length).replace(/^[،.\s]+/, '').trim()
            : undefined;

        allocations.push({
          label,
          rangeText,
          maxPct,
          minPct,
          note: note || undefined,
          color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
        });
        continue;
      }
    }

    if (isBullet) {
      otherBullets.push(cleanLine);
    } else {
      introParagraphs.push(cleanLine);
    }
  }

  return { introParagraphs, allocations, otherBullets };
}

export function filterPriceHistoryByRange(
  rawPoints: FundPricePoint[],
  range: FundRangeKey
): { points: FundPricePoint[]; periodReturnPct: number | null } {
  const valid = rawPoints
    .filter((p) => p.date && typeof p.price === 'number' && Number.isFinite(p.price) && p.price > 0)
    .slice()
    .sort((a, b) => a.date.localeCompare(b.date));

  if (valid.length === 0) return { points: [], periodReturnPct: null };

  const lastDate = new Date(valid[valid.length - 1].date);
  let cutoff = new Date(lastDate);

  switch (range) {
    case '1W':
      cutoff.setDate(cutoff.getDate() - 7);
      break;
    case '1M':
      cutoff.setMonth(cutoff.getMonth() - 1);
      break;
    case '3M':
      cutoff.setMonth(cutoff.getMonth() - 3);
      break;
    case '6M':
      cutoff.setMonth(cutoff.getMonth() - 6);
      break;
    case 'YTD':
      cutoff = new Date(lastDate.getFullYear(), 0, 1);
      break;
    case '1Y':
      cutoff.setFullYear(cutoff.getFullYear() - 1);
      break;
    case '3Y':
      cutoff.setFullYear(cutoff.getFullYear() - 3);
      break;
    case '5Y':
      cutoff.setFullYear(cutoff.getFullYear() - 5);
      break;
  }

  const cutoffIso = cutoff.toISOString().slice(0, 10);
  const filtered = valid.filter((p) => p.date.slice(0, 10) >= cutoffIso);
  const points = filtered.length >= 2 ? filtered : valid.slice(-Math.min(valid.length, 2));

  if (points.length < 2 || points[0].price <= 0) {
    return { points, periodReturnPct: null };
  }

  const ret = ((points[points.length - 1].price - points[0].price) / points[0].price) * 100;
  return { points, periodReturnPct: Math.round(ret * 100) / 100 };
}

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

export function matchStartaFund(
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
