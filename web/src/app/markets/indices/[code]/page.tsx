'use client';

import React, { use, useEffect, useState } from 'react';
import Link from 'next/link';
import { ArrowRight } from 'lucide-react';
import { apiFetch } from '@/lib/api';

interface ConstituentRow {
  ticker: string;
  nameAr?: string;
  weight?: number | null;
  closePrice?: number | null;
  shariahStatus?: string;
}

export default function IndexDetailPage({ params }: { params: Promise<{ code: string }> }) {
  const { code } = use(params);
  const [items, setItems] = useState<ConstituentRow[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const res = await apiFetch<{ items?: ConstituentRow[] }>(
          `/api/indices/${encodeURIComponent(code)}/constituents?page=1&pageSize=100`
        );
        if (active && res?.items) setItems(res.items);
      } catch {
        // ignore
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [code]);

  return (
    <div className="max-w-[1040px] mx-auto px-4 sm:px-6 py-9">
      <Link href="/markets" className="inline-flex items-center gap-1.5 text-[13.5px] font-bold text-[var(--ink-muted)] no-underline mb-5 hover:text-[var(--accent)]">
        <ArrowRight className="w-4 h-4" />
        <span>العودة لبوابة الأسواق</span>
      </Link>

      <h1 className="text-2xl sm:text-3xl font-extrabold mb-6 num-ltr">{code.toUpperCase()} — مكونات المؤشر</h1>

      <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] overflow-x-auto">
        {loading ? (
          <p className="p-6 text-[var(--ink-muted)]">جاري التحميل...</p>
        ) : (
          <table className="w-full border-collapse text-[13.5px]">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
                <th className="py-3 px-4 text-start">السهم</th>
                <th className="py-3 px-4 text-start">الرمز</th>
                <th className="py-3 px-4 text-start">السعر</th>
                <th className="py-3 px-4 text-start">الوزن</th>
              </tr>
            </thead>
            <tbody>
              {items.map((row) => (
                <tr key={row.ticker} className="border-b border-[var(--border)] last:border-b-0">
                  <td className="py-3 px-4">
                    <Link href={`/markets/stocks/${row.ticker}`} className="font-bold text-[var(--ink)] no-underline hover:text-[var(--accent)]">
                      {row.nameAr || row.ticker}
                    </Link>
                  </td>
                  <td className="py-3 px-4 num-ltr font-bold">{row.ticker}</td>
                  <td className="py-3 px-4 num-ltr">{row.closePrice != null ? row.closePrice.toFixed(2) : '—'}</td>
                  <td className="py-3 px-4 num-ltr">{row.weight != null ? `${row.weight.toFixed(2)}%` : '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
}
