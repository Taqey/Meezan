'use client';

import React from 'react';
import Link from 'next/link';
import { ChevronLeft, Trash2 } from 'lucide-react';

interface FavoritesTabProps {
  favs: string[];
  onRemoveFav: (ticker: string) => void;
}

export function FavoritesTab({ favs, onRemoveFav }: FavoritesTabProps) {
  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
      {favs.length === 0 ? (
        <div className="text-center py-8">
          <p className="text-[var(--ink-secondary)] mb-4">لم تضف أي أسهم للمفضلة بعد.</p>
          <Link href="/markets" className="px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold no-underline">
            تصفح الأسهم الآن
          </Link>
        </div>
      ) : (
        <div className="flex flex-col gap-2.5">
          {favs.map((sym) => (
            <div key={sym} className="flex items-center justify-between p-3.5 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
              <Link href={`/markets/stocks/${sym}`} className="font-extrabold num-ltr text-[15px] no-underline text-[var(--ink)]">
                {sym}
              </Link>
              <div className="flex items-center gap-2">
                <Link href={`/markets/stocks/${sym}`} className="inline-flex items-center gap-1 text-[13px] font-bold text-[var(--accent)] no-underline">
                  <span>التفاصيل</span>
                  <ChevronLeft className="w-4 h-4" />
                </Link>
                <button type="button" onClick={() => onRemoveFav(sym)} className="text-[var(--bad)] p-1.5 cursor-pointer" aria-label="حذف">
                  <Trash2 className="w-4 h-4" />
                </button>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
