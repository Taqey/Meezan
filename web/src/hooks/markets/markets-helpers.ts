import type { FundRow, SectorRow, StockRow } from '../../components/markets/types';
import {
  getUnmatchedStartaFunds,
  inferStartaFundMeta,
  type StartaFundSnapshot,
} from '../../lib/fund-description';
import { isDroppedStartaDuplicate } from '../../lib/fund-display';
import { resolveEffectiveStockChangePct } from '../../lib/otc-stocks';

export interface TvStockQuote {
  price?: number | null;
  changePct?: number | null;
  marketCap?: number | null;
  pe?: number | null;
  pb?: number | null;
  hasLogo?: boolean;
}

export interface TvIndexQuote {
  value?: number | null;
  changePct?: number | null;
}

export interface SndukLiveFundQuote {
  currentPrice?: number | null;
  dailyChange?: number | null;
  return1Y?: number | null;
}

export function mergeFundsWithLive(
  allFunds: FundRow[],
  startaFunds: StartaFundSnapshot[],
  sndukLiveMap: Record<string, SndukLiveFundQuote>
): FundRow[] {
  const base =
    startaFunds.length === 0
      ? allFunds
      : [
          ...allFunds,
          ...getUnmatchedStartaFunds(allFunds, startaFunds)
            .filter((s) => !isDroppedStartaDuplicate(s.slug))
            .map((s, i): FundRow => {
              const meta = inferStartaFundMeta(s);
              return {
                id: -(i + 1),
                slug: s.slug,
                nameAr: s.nameAr,
                displayName: s.nameAr,
                nameEn: s.nameEn,
                assetManagerNameAr: s.managerAr,
                typeNameAr: meta.typeNameAr,
                logoUrl: s.logoUrl,
                currentPrice: s.latestNav,
                return1Y: s.return1Y,
                isIslamic: meta.isIslamic,
              };
            }),
        ];
  if (Object.keys(sndukLiveMap).length === 0) return base;
  return base.map((f) => {
    const live = sndukLiveMap[f.slug];
    if (!live) return f;
    return {
      ...f,
      currentPrice: live.currentPrice ?? f.currentPrice,
      dailyChange: live.dailyChange ?? f.dailyChange,
      return1Y: live.return1Y ?? f.return1Y,
    };
  });
}

export function parseSectorContribChangeMap(sectors: SectorRow[]): Record<string, number> {
  const map: Record<string, number> = {};
  for (const sec of sectors) {
    if (!sec.topContributorsJson) continue;
    try {
      const parsed = JSON.parse(sec.topContributorsJson) as Array<{ Stock?: string; Change?: number }>;
      if (!Array.isArray(parsed)) continue;
      for (const item of parsed) {
        if (item.Stock && typeof item.Change === 'number' && Number.isFinite(item.Change)) {
          map[item.Stock.toUpperCase()] = item.Change;
        }
      }
    } catch {
      // ignore malformed json
    }
  }
  return map;
}

export function resolveStockChangePctFromSources(
  stock: { ticker: string; changePct?: number | null },
  tvLiveMap: Record<string, TvStockQuote>,
  sectorContribChangeMap: Record<string, number>,
  dailyChangeMap: Record<string, number>
): number | null {
  const key = stock.ticker.toUpperCase();
  const tv = tvLiveMap[key];
  let raw: number | null = null;
  if (stock.changePct != null && Number.isFinite(stock.changePct)) raw = stock.changePct;
  else if (tv?.changePct != null && Number.isFinite(tv.changePct)) raw = tv.changePct;
  else if (sectorContribChangeMap[key] != null) raw = sectorContribChangeMap[key];
  else if (dailyChangeMap[key] != null) raw = dailyChangeMap[key];
  return resolveEffectiveStockChangePct(stock.ticker, raw);
}

export function enrichStockWithLive(
  s: StockRow,
  tvLiveMap: Record<string, TvStockQuote>,
  sectorContribChangeMap: Record<string, number>,
  dailyChangeMap: Record<string, number>
): StockRow {
  const tv = tvLiveMap[s.ticker.toUpperCase()];
  return {
    ...s,
    closingPrice: s.closingPrice ?? tv?.price,
    changePct: resolveStockChangePctFromSources(s, tvLiveMap, sectorContribChangeMap, dailyChangeMap),
    marketCap: s.marketCap ?? tv?.marketCap,
    peRatio: s.peRatio ?? tv?.pe,
    pbRatio: s.pbRatio ?? tv?.pb,
  };
}
