import { useCallback, useEffect, useState } from 'react';

const FAV_KEY = 'meezan_fav_symbols';

export function useFavoriteTickers() {
  const [favs, setFavs] = useState<string[]>([]);

  useEffect(() => {
    void Promise.resolve().then(() => {
      try {
        const raw = localStorage.getItem(FAV_KEY);
        if (raw) setFavs(JSON.parse(raw));
      } catch {
        // ignore
      }
    });
  }, []);

  const removeFav = useCallback((sym: string) => {
    setFavs((prev) => {
      const next = prev.filter((x) => x !== sym);
      localStorage.setItem(FAV_KEY, JSON.stringify(next));
      return next;
    });
  }, []);

  return { favs, removeFav };
}
