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
