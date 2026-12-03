'use client';

import React, { use, useEffect, useState } from 'react';
import Link from 'next/link';
import { ArrowRight } from 'lucide-react';
import { apiFetch } from '@/lib/api';

interface FundDetail {
  id: number;
  nameAr: string;
  nameEn?: string;
  descriptionAr?: string;
  assetManagerNameAr?: string;
  typeNameAr?: string;
  isIslamic?: boolean;
  currentPrice?: number | null;
  dailyChange?: number | null;
  return1M?: number | null;
  return3M?: number | null;
  return6M?: number | null;
  return1Y?: number | null;
  managementFee?: number | null;
  minInvestment?: number | null;
}

export default function FundDetailPage({ params }: { params: Promise<{ slug: string }> }) {
  const { slug } = use(params);
  const [fund, setFund] = useState<FundDetail | null>(null);
  const [loading, setLoading] = useState(true);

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
    return () => {
      active = false;
    };
  }, [slug]);

  if (loading) {
    return <div className="max-w-[1000px] mx-auto px-4 py-16 text-[var(--ink-muted)]">جاري تحميل بيانات الصندوق...</div>;
  }

  if (!fund) {
    return (
      <div className="max-w-[1000px] mx-auto px-4 py-16">
        <p className="mb-4">تعذر العثور على الصندوق المطلوب.</p>
        <Link href="/markets" className="font-bold text-[var(--accent)]">العودة للأسواق</Link>
      </div>
    );
  }

  return (
    <div className="max-w-[1040px] mx-auto px-4 sm:px-6 py-9">
      <Link href="/markets" className="inline-flex items-center gap-1.5 text-[13.5px] font-bold text-[var(--ink-muted)] no-underline mb-5 hover:text-[var(--accent)]">
        <ArrowRight className="w-4 h-4" />
        <span>العودة لبوابة الأسواق</span>
      </Link>

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm">
        <div className="flex flex-wrap items-start justify-between gap-4 mb-6">
          <div>
            <div className="flex flex-wrap gap-2 mb-2">
              <span className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--surface-subtle)]">{fund.typeNameAr || 'صندوق استثماري'}</span>
              <span className={`px-3 py-1 rounded-full text-[12px] font-bold ${fund.isIslamic ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--surface-subtle)]'}`}>
                {fund.isIslamic ? 'متوافق شرعياً' : 'تقليدي'}
              </span>
            </div>
            <h1 className="text-2xl sm:text-3xl font-extrabold m-0">{fund.nameAr}</h1>
            <p className="text-[14px] text-[var(--ink-muted)] mt-1 mb-0">{fund.assetManagerNameAr}</p>
          </div>

          {fund.return1Y != null && (
            <div className="text-end p-4 rounded-2xl bg-[var(--good-soft)]">
              <span className="block text-[12px] text-[var(--good)] font-bold">العائد السنوي</span>
              <strong className="num-ltr text-2xl font-extrabold text-[var(--good)]">
                {fund.return1Y >= 0 ? '+' : ''}{fund.return1Y.toFixed(2)}%
              </strong>
            </div>
          )}
        </div>

        {fund.descriptionAr && (
          <p className="text-[15px] text-[var(--ink-secondary)] leading-relaxed mb-6">{fund.descriptionAr}</p>
        )}

        <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
          <MetricBox label="سعر الوثيقة" val={fund.currentPrice != null ? `${fund.currentPrice.toFixed(2)} ج.م` : '—'} />
          <MetricBox label="عائد 3 أشهر" val={fund.return3M != null ? `${fund.return3M.toFixed(2)}%` : '—'} />
          <MetricBox label="عائد 6 أشهر" val={fund.return6M != null ? `${fund.return6M.toFixed(2)}%` : '—'} />
          <MetricBox label="المصاريف الإدارية" val={fund.managementFee != null ? `${fund.managementFee}%` : '—'} />
        </div>
      </div>
    </div>
  );
}

function MetricBox({ label, val }: { label: string; val: string }) {
  return (
    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
      <span className="block text-[12px] text-[var(--ink-muted)] mb-1">{label}</span>
      <strong className="num-ltr text-[17px] font-extrabold">{val}</strong>
    </div>
  );
}
