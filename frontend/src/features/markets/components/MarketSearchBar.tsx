'use client';

import React from 'react';
import Link from 'next/link';
import { Search, X } from 'lucide-react';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import type { MarketSearchState } from '../hooks/useMarketSearch';
import { formatPrice, formatSignedPct, getChangeTone } from '../lib/formatMarketNumber';

export interface MarketSearchBarProps {
  search: MarketSearchState;
}

export function MarketSearchBar({ search }: MarketSearchBarProps) {
  const { query, setQuery, results, loading, clear } = search;
  const hasQuery = query.trim().length >= 2;
  const totalFound = (results?.stocks.length ?? 0) + (results?.funds.length ?? 0);

  return (
    <div className="relative">
      <label htmlFor="market-unified-search" className="sr-only">
        ابحث عن سهم أو صندوق
      </label>
      <div className="relative flex items-center">
        <Search
          size={20}
          aria-hidden="true"
          className="pointer-events-none absolute start-4 text-[#06150F]/50"
        />
        <input
          id="market-unified-search"
          type="search"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder="ابحث بالاسم أو الكود (مثل: COMI، التجاري، بلتون، دهب)..."
          className="min-h-[54px] w-full rounded-full border border-[#C4D3CB] bg-[#EFF5F1] pe-12 ps-12 text-[16px] text-[#06150F] placeholder:text-[#43534B] focus:border-[#06281E] focus:bg-white focus:outline-none"
        />
        {query && (
          <button
            type="button"
            onClick={clear}
            aria-label="مسح البحث"
            className="absolute end-2 inline-flex h-10 w-10 items-center justify-center rounded-full text-[#06150F]/65 hover:bg-black/5"
          >
            <X size={18} />
          </button>
        )}
      </div>

      {hasQuery && (
        <div className="absolute inset-x-0 top-[calc(100%+8px)] z-30 max-h-[70vh] overflow-y-auto rounded-[28px] border border-[#C4D3CB] bg-white p-4 shadow-xl">
          {loading ? (
            <div className="flex items-center justify-center gap-3 py-6 text-[15px] text-[#06150F]/70">
              <Spinner size={20} />
              <span>بندوّر في السوق...</span>
            </div>
          ) : totalFound === 0 ? (
            <p className="py-6 text-center text-[15px] text-[#06150F]/65">
              مفيش نتائج مطابقة لـ «{query.trim()}». جرّب كود السهم أو اسم الشركة.
            </p>
          ) : (
            <div className="space-y-5">
              {results && results.stocks.length > 0 && (
                <div>
                  <p className="mb-2 px-2 font-heading text-[13px] font-semibold text-[#06150F]/60">
                    الأسهم ({results.stocksTotal})
                  </p>
                  <ul className="divide-y divide-[#C4D3CB]/50">
                    {results.stocks.map((stock) => {
                      const tone = getChangeTone(stock.changePct);
                      return (
                        <li key={stock.ticker}>
                          <Link
                            href={`/markets/stocks/${encodeURIComponent(stock.ticker)}`}
                            onClick={clear}
                            className="flex min-h-[52px] items-center justify-between gap-3 rounded-xl px-2 py-2.5 transition-colors hover:bg-[#EFF5F1]"
                          >
                            <div className="min-w-0">
                              <p className="truncate font-semibold text-[#06150F]">{stock.name}</p>
                              <p className="text-[13px] font-medium text-[#06150F]/55">
                                <Num>{stock.ticker}</Num>
                              </p>
                            </div>
                            <div className="shrink-0 text-end">
                              <Num className="block text-[15px] font-semibold text-[#06150F]">
                                {formatPrice(stock.price)} ج.م
                              </Num>
                              {stock.changePct !== undefined && (
                                <Num
                                  className={`block text-[13px] font-semibold ${
                                    tone === 'positive'
                                      ? 'text-[#0A6B4C]'
                                      : tone === 'negative'
                                        ? 'text-[#D93829]'
                                        : 'text-[#06150F]/60'
                                  }`}
                                >
                                  {formatSignedPct(stock.changePct)}
                                </Num>
                              )}
                            </div>
                          </Link>
                        </li>
                      );
                    })}
                  </ul>
                </div>
              )}

              {results && results.funds.length > 0 && (
                <div>
                  <p className="mb-2 px-2 font-heading text-[13px] font-semibold text-[#06150F]/60">
                    الصناديق ({results.fundsTotal})
                  </p>
                  <ul className="divide-y divide-[#C4D3CB]/50">
                    {results.funds.map((fund) => (
                      <li key={fund.code}>
                        <Link
                          href={`/markets/funds/${encodeURIComponent(fund.code)}`}
                          onClick={clear}
                          className="flex min-h-[52px] items-center justify-between gap-3 rounded-xl px-2 py-2.5 transition-colors hover:bg-[#EFF5F1]"
                        >
                          <div className="min-w-0">
                            <p className="truncate font-semibold text-[#06150F]">{fund.name}</p>
                            <p className="text-[13px] font-medium text-[#06150F]/55">
                              <Num>{fund.code}</Num>
                            </p>
                          </div>
                          {fund.metric !== undefined && (
                            <Num
                              className={`shrink-0 text-[14px] font-semibold ${
                                fund.metric >= 0 ? 'text-[#0A6B4C]' : 'text-[#D93829]'
                              }`}
                            >
                              {formatSignedPct(fund.metric)}
                            </Num>
                          )}
                        </Link>
                      </li>
                    ))}
                  </ul>
                </div>
              )}
            </div>
          )}
        </div>
      )}
    </div>
  );
}
