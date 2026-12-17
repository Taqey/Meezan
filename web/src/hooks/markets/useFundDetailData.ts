import { useEffect, useMemo, useState } from 'react';
import { apiFetch, fetchStaticJson } from '@/lib/api';
import {
  computeAllocationScenarios,
  filterPriceHistoryByRange,
  inferStartaFundMeta,
  matchStartaFund,
  parseFundDescription,
  type FundPricePoint,
  type FundRangeKey,
  type StartaFundSnapshot,
} from '@/lib/fund-description';
import {
  resolveFundBankLabel,
  resolveFundLogo,
  resolveFundShortName,
  selectSimilarFunds,
  type SimilarFundCandidate,
} from '@/lib/fund-display';

export interface FundDetail {
  id: number;
  nameAr: string;
  displayName?: string;
  nameEn?: string;
  descriptionAr?: string;
  investmentStrategy?: string;
  assetManagerName?: string;
  assetManagerNameAr?: string;
  typeNameAr?: string;
  logoUrl?: string | null;
  prospectusUrl?: string | null;
  isIslamic?: boolean;
  currentPrice?: number | null;
  dailyChange?: number | null;
  return1M?: number | null;
  return3M?: number | null;
  return6M?: number | null;
  return1Y?: number | null;
  return3Y?: number | null;
  managementFee?: number | null;
  minimumInvestment?: string | number | null;
  currency?: string;
  priceHistory?: FundPricePoint[];
  similarFunds?: SimilarFundCandidate[];
}

export function useFundDetailData(slug: string) {
  const [fund, setFund] = useState<FundDetail | null>(null);
  const [startaFunds, setStartaFunds] = useState<StartaFundSnapshot[]>([]);
  const [startaLoaded, setStartaLoaded] = useState(false);
  const [startaSlugPoints, setStartaSlugPoints] = useState<Array<[string, number]>>([]);
  const [loading, setLoading] = useState(true);
  const [range, setRange] = useState<FundRangeKey>('YTD');
  const [allocMode, setAllocMode] = useState<'normal' | 'defensive'>('normal');

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const res = await apiFetch<FundDetail>(`/api/funds/slug/${encodeURIComponent(slug)}`);
        if (active) setFund(res);
      } catch {
        // ignore
      } finally {
        if (active) setLoading(false);
      }
    })();
    fetchStaticJson<{ funds?: StartaFundSnapshot[] }>('/data/starta-funds.json')
      .then((d) => {
        if (active && Array.isArray(d?.funds)) setStartaFunds(d.funds);
      })
      .catch(() => {})
      .finally(() => {
        if (active) setStartaLoaded(true);
      });
    return () => {
      active = false;
    };
  }, [slug]);

  const effectiveFund = useMemo<FundDetail | null>(() => {
    if (fund) return fund;
    const s = startaFunds.find((item) => item.slug.toLowerCase() === slug.toLowerCase());
    if (!s) return null;
    const meta = inferStartaFundMeta(s);
    return {
      id: 0,
      nameAr: s.nameAr,
      displayName: s.nameAr,
      nameEn: s.nameEn,
      assetManagerNameAr: s.managerAr,
      typeNameAr: meta.typeNameAr,
      logoUrl: s.logoUrl,
      isIslamic: meta.isIslamic,
      currentPrice: s.latestNav,
      return3M: s.return3M,
      return1Y: s.return1Y,
      return3Y: s.return3Y,
      currency: s.currency || 'ج.م',
    };
  }, [fund, startaFunds, slug]);

  const startaMatch = useMemo(
    () =>
      effectiveFund
        ? matchStartaFund(
            {
              slug,
              nameAr: effectiveFund.nameAr,
              displayName: effectiveFund.displayName,
              nameEn: effectiveFund.nameEn,
            },
            startaFunds
          )
        : null,
    [effectiveFund, slug, startaFunds]
  );

  useEffect(() => {
    if (!startaMatch?.slug) {
      void Promise.resolve().then(() => setStartaSlugPoints([]));
      return;
    }
    let active = true;
    const safeSlug = startaMatch.slug.replace(/[<>:"/\\|?*]/g, '_');
    fetchStaticJson<{ points?: Array<[string, number]> }>(
      `/data/history/funds/${encodeURIComponent(safeSlug)}.json`
    )
      .then((d) => {
        if (active && Array.isArray(d?.points)) setStartaSlugPoints(d.points);
      })
      .catch(() => {
        if (active) setStartaSlugPoints([]);
      });
    return () => {
      active = false;
    };
  }, [startaMatch?.slug]);

  const similarFundsList = useMemo(() => {
    if (!effectiveFund) return [] as SimilarFundCandidate[];
    const candidates: SimilarFundCandidate[] = startaFunds.map((s) => {
      const meta = inferStartaFundMeta(s);
      return {
        slug: s.slug,
        nameAr: s.nameAr,
        nameEn: s.nameEn,
        assetManagerNameAr: s.managerAr,
        typeNameAr: meta.typeNameAr,
        isIslamic: meta.isIslamic,
        return1Y: s.return1Y,
        returnYtd: s.returnYtd,
        latestNav: s.latestNav,
        logoUrl: s.logoUrl,
      };
    });
    return selectSimilarFunds(
      {
        slug,
        typeNameAr: effectiveFund.typeNameAr,
        nameAr: effectiveFund.nameAr,
        displayName: effectiveFund.displayName,
        nameEn: effectiveFund.nameEn,
        isIslamic: effectiveFund.isIslamic,
      },
      effectiveFund.similarFunds,
      candidates,
      4
    );
  }, [effectiveFund, slug, startaFunds]);

  const effectivePriceHistory = useMemo(() => {
    const byDate = new Map<string, number>();
    for (const p of effectiveFund?.priceHistory ?? []) {
      const dt = p.date ? p.date.slice(0, 10) : '';
      if (dt && typeof p.price === 'number' && p.price > 0) {
        byDate.set(dt, p.price);
      }
    }
    for (const [dt, nav] of startaSlugPoints) {
      if (dt && typeof nav === 'number' && nav > 0) {
        byDate.set(dt.slice(0, 10), nav);
      }
    }
    if (startaMatch?.latestNav != null && startaMatch.latestNav > 0 && startaMatch.lastNavDate) {
      byDate.set(startaMatch.lastNavDate.slice(0, 10), startaMatch.latestNav);
    }
    return Array.from(byDate.entries())
      .sort((a, b) => a[0].localeCompare(b[0]))
      .map(([date, price]) => ({ date, price }));
  }, [effectiveFund?.priceHistory, startaMatch, startaSlugPoints]);

  const parsedDesc = useMemo(
    () => parseFundDescription(effectiveFund?.descriptionAr, slug),
    [effectiveFund?.descriptionAr, slug]
  );
  const scenarios = useMemo(
    () => computeAllocationScenarios(parsedDesc.allocations, effectiveFund?.descriptionAr),
    [parsedDesc.allocations, effectiveFund?.descriptionAr]
  );

  const chartData = useMemo(
    () => filterPriceHistoryByRange(effectivePriceHistory, range),
    [effectivePriceHistory, range]
  );
  const computedYtd = useMemo(
    () => filterPriceHistoryByRange(effectivePriceHistory, 'YTD').periodReturnPct,
    [effectivePriceHistory]
  );
  const computed3M = useMemo(
    () => filterPriceHistoryByRange(effectivePriceHistory, '3M').periodReturnPct,
    [effectivePriceHistory]
  );
  const computed6M = useMemo(
    () => filterPriceHistoryByRange(effectivePriceHistory, '6M').periodReturnPct,
    [effectivePriceHistory]
  );

  const svgGeometry = useMemo(() => {
    const pts = chartData.points;
    if (pts.length < 2) return null;
    const W = 720;
    const H = 210;
    const PAD = 16;
    const minP = Math.min(...pts.map((p) => p.price));
    const maxP = Math.max(...pts.map((p) => p.price));
    const span = Math.max(1e-6, maxP - minP);

    const coords = pts.map((p, i) => {
      const x = PAD + (i / (pts.length - 1)) * (W - PAD * 2);
      const y = H - PAD - ((p.price - minP) / span) * (H - PAD * 2);
      return { x, y, ...p };
    });

    const linePath = coords.map((c, i) => `${i === 0 ? 'M' : 'L'} ${c.x.toFixed(1)} ${c.y.toFixed(1)}`).join(' ');
    const areaPath = `${linePath} L ${coords[coords.length - 1].x.toFixed(1)} ${H - PAD} L ${coords[0].x.toFixed(1)} ${H - PAD} Z`;
    return { W, H, coords, linePath, areaPath, minP, maxP };
  }, [chartData.points]);

  const displayTitle = effectiveFund
    ? resolveFundShortName({
        slug,
        displayName: effectiveFund.displayName,
        nameAr: effectiveFund.nameAr,
      })
    : '';
  const managerName =
    effectiveFund?.assetManagerName || effectiveFund?.assetManagerNameAr || startaMatch?.managerAr;
  const bankLabel = resolveFundBankLabel(slug);
  const effectiveLogo = effectiveFund
    ? resolveFundLogo({
        slug,
        assetManagerName: effectiveFund.assetManagerName,
        assetManagerNameAr: effectiveFund.assetManagerNameAr || startaMatch?.managerAr,
        logoUrl: effectiveFund.logoUrl || startaMatch?.logoUrl,
      })
    : null;
  const effectivePrice =
    startaMatch?.latestNav != null && startaMatch.latestNav > 0
      ? startaMatch.latestNav
      : effectiveFund?.currentPrice != null && effectiveFund.currentPrice > 0
      ? effectiveFund.currentPrice
      : null;
  const effectiveCurrency = effectiveFund?.currency || startaMatch?.currency || 'ج.م';
  const ytdReturn =
    startaMatch?.returnYtd ?? computedYtd ?? startaMatch?.return1Y ?? effectiveFund?.return1Y ?? null;
  const rawApiProspectus = effectiveFund?.prospectusUrl?.trim() || null;
  const effectiveProspectusUrl =
    rawApiProspectus && !rawApiProspectus.includes('supabase.co')
      ? rawApiProspectus
      : parsedDesc.prospectusUrl || rawApiProspectus || null;
  const extraProspectusUrls = (parsedDesc.additionalProspectusUrls ?? []).filter(
    (item) => item.url && item.url !== effectiveProspectusUrl
  );
  const ret3M = startaMatch?.return3M ?? computed3M ?? effectiveFund?.return3M ?? null;
  const ret6M = computed6M ?? effectiveFund?.return6M ?? null;

  const startaRangeReturn: number | null =
    range === '3M'
      ? startaMatch?.return3M ?? null
      : range === 'YTD'
      ? startaMatch?.returnYtd ?? null
      : range === '1Y'
      ? startaMatch?.return1Y ?? null
      : range === '3Y'
      ? startaMatch?.return3Y ?? null
      : range === '5Y'
      ? startaMatch?.return5Y ?? null
      : null;
  const displayRangeReturn = startaRangeReturn ?? chartData.periodReturnPct;

  const activeSlices =
    allocMode === 'defensive' && scenarios.isFlexible ? scenarios.defensive : scenarios.normal;

  return {
    loading,
    fund,
    effectiveFund,
    startaLoaded,
    startaMatch,
    range,
    setRange,
    allocMode,
    setAllocMode,
    displayTitle,
    managerName,
    bankLabel,
    effectiveLogo,
    effectivePrice,
    effectiveCurrency,
    ytdReturn,
    effectiveProspectusUrl,
    extraProspectusUrls,
    ret3M,
    ret6M,
    displayRangeReturn,
    chartData,
    svgGeometry,
    parsedDesc,
    scenarios,
    activeSlices,
    similarFundsList,
  };
}
