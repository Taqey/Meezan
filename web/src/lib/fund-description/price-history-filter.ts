import type { FundPricePoint, FundRangeKey } from './types';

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

