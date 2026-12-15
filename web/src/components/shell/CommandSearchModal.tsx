'use client';

import React, { useEffect, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { Search, X } from 'lucide-react';
import { apiFetch } from '@/lib/api';

interface SearchResults {
  funds: Array<{ id: number; slug: string; nameAr: string; return1Y?: number; isIslamic?: boolean }>;
  stocks: Array<{ id: number; ticker: string; nameAr?: string; nameEn?: string }>;
  indices: Array<{ id: number; code: string; nameAr?: string }>;
}

export function CommandSearchModal({
  open,
  onClose,
  onNavigate,
}: {
  open: boolean;
  onClose: () => void;
  onNavigate: (href: string) => void;
}) {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<SearchResults>({ funds: [], stocks: [], indices: [] });
  const [searching, setSearching] = useState(false);

  useEffect(() => {
    if (!open) return;
    const term = query.trim();
    if (!term) {
      setResults({ funds: [], stocks: [], indices: [] });
      return;
    }
    const timer = setTimeout(async () => {
      setSearching(true);
      try {
        const data = await apiFetch<SearchResults>(`/api/public/search?q=${encodeURIComponent(term)}`);
        setResults(data);
      } catch {
        setResults({ funds: [], stocks: [], indices: [] });
      } finally {
        setSearching(false);
      }
    }, 180);
    return () => clearTimeout(timer);
  }, [query, open]);

  const handleSelect = (href: string) => {
    setQuery('');
    onClose();
    onNavigate(href);
  };

  return (
    <AnimatePresence>
      {open && (
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          exit={{ opacity: 0 }}
          onClick={onClose}
          className="fixed inset-0 z-[70] bg-black/50 backdrop-blur-sm flex items-start justify-center pt-16 sm:pt-24 px-4"
        >
          <motion.div
            initial={{ opacity: 0, y: -14, scale: 0.97 }}
            animate={{ opacity: 1, y: 0, scale: 1 }}
            exit={{ opacity: 0, y: -10, scale: 0.97 }}
            transition={{ duration: 0.22, ease: [0.16, 1, 0.3, 1] }}
            onClick={(e) => e.stopPropagation()}
            className="w-full max-w-xl rounded-2xl bg-[var(--surface)] border border-[var(--border-strong)] shadow-2xl overflow-hidden"
          >
            <div className="group flex items-center gap-3 px-4 py-3.5 border-b border-[var(--border)] focus-within:border-[var(--accent)] transition-colors duration-200">
              <Search className="w-4 h-4 text-[var(--ink-muted)] group-focus-within:text-[var(--accent)] shrink-0" />
              <input
                autoFocus
                value={query}
                onChange={(e) => setQuery(e.target.value)}
                placeholder="ابحث عن صندوق، سهم (مثل COMI)، أو مؤشر..."
                className="search-input-bare w-full bg-transparent border-0 text-[15px] text-[var(--ink)] placeholder:text-[var(--ink-muted)]"
              />
              {query && (
                <button
                  type="button"
                  onClick={() => setQuery('')}
                  aria-label="مسح البحث"
                  className="p-1 rounded-md text-[var(--ink-muted)] hover:text-[var(--ink)] hover:bg-[var(--surface-subtle)] cursor-pointer transition-colors"
                >
                  <X className="w-3.5 h-3.5" />
                </button>
              )}
              <button
                type="button"
                onClick={onClose}
                className="text-[11px] font-bold px-2 py-0.5 rounded-md bg-[var(--surface-subtle)] text-[var(--ink-muted)] hover:text-[var(--ink)] cursor-pointer transition-colors"
              >
                ESC
              </button>
            </div>
            <div className="max-h-80 overflow-y-auto p-3 flex flex-col gap-3">
              {searching && <p className="text-[13px] text-[var(--ink-muted)] px-2">جاري البحث...</p>}
              {!searching && query.trim() && !results.funds.length && !results.stocks.length && !results.indices.length && (
                <p className="text-[13px] text-[var(--ink-muted)] px-2">لا توجد نتائج مطابقة.</p>
              )}
              {results.funds.length > 0 && (
                <div>
                  <div className="text-[11.5px] font-bold text-[var(--ink-muted)] px-2 mb-1">الصناديق</div>
                  {results.funds.map((f) => (
                    <button
                      key={f.id}
                      type="button"
                      onClick={() => handleSelect(`/markets/funds/${f.slug}`)}
                      className="w-full text-start px-3 py-2 rounded-xl hover:bg-[var(--surface-subtle)] flex items-center justify-between text-[13.5px] cursor-pointer"
                    >
                      <span className="font-semibold">{f.nameAr}</span>
                      {f.return1Y != null && (
                        <span className="num-ltr font-bold text-[var(--good)]">+{f.return1Y.toFixed(1)}%</span>
                      )}
                    </button>
                  ))}
                </div>
              )}
              {results.stocks.length > 0 && (
                <div>
                  <div className="text-[11.5px] font-bold text-[var(--ink-muted)] px-2 mb-1">الأسهم</div>
                  {results.stocks.map((s) => (
                    <button
                      key={s.id}
                      type="button"
                      onClick={() => handleSelect(`/markets/stocks/${s.ticker}`)}
                      className="w-full text-start px-3 py-2 rounded-xl hover:bg-[var(--surface-subtle)] flex items-center justify-between text-[13.5px] cursor-pointer"
                    >
                      <span className="font-semibold">{s.nameAr || s.nameEn}</span>
                      <span className="num-ltr text-[12px] font-bold text-[var(--ink-muted)]">{s.ticker}</span>
                    </button>
                  ))}
                </div>
              )}
              {results.indices.length > 0 && (
                <div>
                  <div className="text-[11.5px] font-bold text-[var(--ink-muted)] px-2 mb-1">المؤشرات</div>
                  {results.indices.map((i) => (
                    <button
                      key={i.id}
                      type="button"
                      onClick={() => handleSelect(`/markets/indices/${i.code}`)}
                      className="w-full text-start px-3 py-2 rounded-xl hover:bg-[var(--surface-subtle)] flex items-center justify-between text-[13.5px] cursor-pointer"
                    >
                      <span className="font-semibold">{i.nameAr}</span>
                      <span className="num-ltr text-[12px] font-bold text-[var(--accent)]">{i.code}</span>
                    </button>
                  ))}
                </div>
              )}
            </div>
          </motion.div>
        </motion.div>
      )}
    </AnimatePresence>
  );
}
