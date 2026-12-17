import { useEffect, useState } from 'react';
import { fetchStaticJson } from '@/lib/api';
import type { StartaFundSnapshot } from '@/lib/fund-description';
import type { SwsStockMetrics } from '@/lib/stock-valuation';
import type { SndukLiveFundQuote, TvIndexQuote, TvStockQuote } from './markets-helpers';

export interface MarketsLiveQuotesState {
  swsMap: Record<string, SwsStockMetrics>;
  startaFunds: StartaFundSnapshot[];
  startaOnly: StartaFundSnapshot[];
  dailyChangeMap: Record<string, number>;
  tvLiveMap: Record<string, TvStockQuote>;
  tvIndicesMap: Record<string, TvIndexQuote>;
  sndukLiveMap: Record<string, SndukLiveFundQuote>;
}

export function useMarketsLiveQuotes(): MarketsLiveQuotesState {
  const [swsMap, setSwsMap] = useState<Record<string, SwsStockMetrics>>({});
  const [startaFunds, setStartaFunds] = useState<StartaFundSnapshot[]>([]);
  const [startaOnly, setStartaOnly] = useState<StartaFundSnapshot[]>([]);
  const [dailyChangeMap, setDailyChangeMap] = useState<Record<string, number>>({});
  const [tvLiveMap, setTvLiveMap] = useState<Record<string, TvStockQuote>>({});
  const [tvIndicesMap, setTvIndicesMap] = useState<Record<string, TvIndexQuote>>({});
  const [sndukLiveMap, setSndukLiveMap] = useState<Record<string, SndukLiveFundQuote>>({});

  useEffect(() => {
    fetchStaticJson<{ stocks?: Record<string, SwsStockMetrics> }>('/data/egx-growth-peg.json')
      .then((d) => {
        if (!d?.stocks) return;
        const map: Record<string, SwsStockMetrics> = {};
        for (const [k, v] of Object.entries(d.stocks)) {
          map[k.toUpperCase()] = v;
        }
        setSwsMap(map);
      })
      .catch(() => {});

    fetchStaticJson<{ funds?: StartaFundSnapshot[] }>('/data/starta-only-funds.json').then((d) => {
      if (Array.isArray(d?.funds)) setStartaOnly(d.funds);
    });

    fetchStaticJson<{ funds?: StartaFundSnapshot[] }>('/data/starta-funds.json')
      .then((d) => {
        if (Array.isArray(d?.funds)) setStartaFunds(d.funds);
      })
      .catch(() => {});

    fetchStaticJson<{ changes?: Record<string, number> }>('/data/stock-daily-changes.json')
      .then((d) => {
        if (d?.changes) setDailyChangeMap(d.changes);
      })
      .catch(() => {});

    fetchStaticJson<{
      stocks?: Record<string, TvStockQuote>;
      indices?: Record<string, TvIndexQuote>;
    }>('/data/tv-live-quotes.json')
      .then((d) => {
        if (d?.stocks) setTvLiveMap(d.stocks);
        if (d?.indices) setTvIndicesMap(d.indices);
      })
      .catch(() => {});

    fetchStaticJson<{ funds?: Record<string, SndukLiveFundQuote> }>('/data/snduk-live-funds.json')
      .then((d) => {
        if (d?.funds) setSndukLiveMap(d.funds);
      })
      .catch(() => {});
  }, []);

  return {
    swsMap,
    startaFunds,
    startaOnly,
    dailyChangeMap,
    tvLiveMap,
    tvIndicesMap,
    sndukLiveMap,
  };
}
