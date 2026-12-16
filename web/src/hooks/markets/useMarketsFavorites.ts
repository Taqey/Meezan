'use client';

import { useCallback, useEffect, useMemo, useState } from 'react';

const FAV_KEY = 'meezan_fav_symbols';

export function useMarketsFavorites() {
  const [favs, setFavs] = useState<string[]>([]);

  useEffect(() => {
    try {
      const raw = localStorage.getItem(FAV_KEY);
      if (raw) setFavs(JSON.parse(raw));
    } catch {
      // ignore storage errors
    }
  }, []);

  const toggleFav = useCallback((symbol: string) => {
    setFavs((prev) => {
      const next = prev.includes(symbol) ? prev.filter((x) => x !== symbol) : [...prev, symbol];
      try {
        localStorage.setItem(FAV_KEY, JSON.stringify(next));
      } catch {
        // ignore storage errors
      }
      return next;
    });
  }, []);

  const favSet = useMemo(() => new Set(favs), [favs]);

  return { favs, favSet, toggleFav };
}
