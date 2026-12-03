'use client';

import React, { use, useEffect, useState } from 'react';
import Link from 'next/link';
import { ArrowRight, CheckCircle2, XCircle } from 'lucide-react';
import { apiFetch } from '@/lib/api';

interface StockMarketData {
  ticker: string;
  nameAr?: string;
  nameEn?: string;
  closingPrice?: number | null;
  fairValue?: number | null;
  peRatio?: number | null;
  pbRatio?: number | null;
  pegRatio?: number | null;
  earningsGrowthRate?: number | null;
  shariahStatus?: string;
}

interface SupportResistance {
  support1?: number | null;
  support2?: number | null;
  resistance1?: number | null;
  resistance2?: number | null;
}

export default function StockDetailPage({ params }: { params: Promise<{ ticker: string }> }) {
  const { ticker } = use(params);
  const [data, setData] = useState<StockMarketData | null>(null);
  const [sr, setSr] = useState<SupportResistance | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      try {
        const [md, srRes] = await Promise.all([
          apiFetch<StockMarketData>(`/api/stocks/${encodeURIComponent(ticker)}/market-data`).catch(() => null),
          apiFetch<SupportResistance>(`/api/stocks/${encodeURIComponent(ticker)}/support-resistance`).catch(() => null),
        ]);
        if (active) {
          setData(md);
          setSr(srRes);
        }
      } finally {
        if (active) setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, [ticker]);

  if (loading) {
    return <div className="max-w-[1040px] mx-auto px-4 py-16 text-[var(--ink-muted)]">جاري تحميل بيانات السهم...</div>;
  }

  if (!data) {
    return (
      <div className="max-w-[1040px] mx-auto px-4 py-16">
        <p className="mb-4">تعذر العثور على بيانات السهم <span className="num-ltr">{ticker}</span>.</p>
        <Link href="/markets" className="font-bold text-[var(--accent)]">العودة للأسواق</Link>
      </div>
    );
  }

  const isCompliant = (data.shariahStatus || '').toLowerCase() === 'compliant';
  const undervalued = data.fairValue != null && data.closingPrice != null && data.fairValue > data.closingPrice;
  const reasonablePeg = data.pegRatio != null && data.pegRatio > 0 && data.pegRatio <= 1.5;
  const nearSupport = sr?.support1 != null && data.closingPrice != null && data.closingPrice <= sr.support1 * 1.05;

  const checklist = [
    { label: 'التوافق الشرعي', ok: isCompliant, detail: isCompliant ? 'متوافق شرعياً' : 'غير متوافق أو قيد المراجعة' },
    { label: 'القيمة العادلة مقابل السعر', ok: undervalued, detail: undervalued ? 'أقل من القيمة العادلة المقدرة' : 'قريب أو أعلى من القيمة العادلة' },
    { label: 'مؤشر النمو PEG Ratio', ok: reasonablePeg, detail: data.pegRatio != null ? `PEG = ${data.pegRatio.toFixed(2)}` : 'غير متوفر بعد' },
    { label: 'القرب من الدعم الفني', ok: nearSupport, detail: sr?.support1 != null ? `أقرب دعم: ${sr.support1.toFixed(2)}` : 'غير محدد' },
    { label: 'اكتمال مضاعفات التقييم', ok: data.peRatio != null && data.pbRatio != null, detail: 'P/E و P/B متاحان' },
  ];

  return (
    <div className="max-w-[1040px] mx-auto px-4 sm:px-6 py-9">
      <Link href="/markets" className="inline-flex items-center gap-1.5 text-[13.5px] font-bold text-[var(--ink-muted)] no-underline mb-5 hover:text-[var(--accent)]">
        <ArrowRight className="w-4 h-4" />
        <span>العودة لبوابة الأسواق</span>
      </Link>

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm mb-6">
        <div className="flex flex-wrap items-start justify-between gap-4 mb-6">
          <div>
            <span className="num-ltr text-[13px] font-extrabold text-[var(--accent)]">{ticker.toUpperCase()}</span>
            <h1 className="text-2xl sm:text-3xl font-extrabold m-0 mt-1">{data.nameAr || data.nameEn || ticker}</h1>
          </div>
          {data.closingPrice != null && (
            <div className="text-end">
              <span className="block text-[12px] text-[var(--ink-muted)]">آخر سعر إغلاق</span>
              <strong className="num-ltr text-3xl font-extrabold">{data.closingPrice.toFixed(2)} EGP</strong>
            </div>
          )}
        </div>

        <div className="grid grid-cols-2 sm:grid-cols-5 gap-3">
          <Box label="القيمة العادلة" val={data.fairValue != null ? data.fairValue.toFixed(2) : '—'} />
          <Box label="P/E" val={data.peRatio != null ? data.peRatio.toFixed(2) : '—'} />
          <Box label="P/B" val={data.pbRatio != null ? data.pbRatio.toFixed(2) : '—'} />
          <Box label="PEG Ratio" val={data.pegRatio != null ? data.pegRatio.toFixed(2) : '—'} />
          <Box label="نمو الأرباح" val={data.earningsGrowthRate != null ? `${data.earningsGrowthRate.toFixed(1)}%` : '—'} />
        </div>
      </div>

      {/* Support & Resistance + 5-Point Pre-Buy Checklist */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
        <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
          <h2 className="text-lg font-extrabold mb-4">مستويات الدعم والمقاومة</h2>
          <div className="grid grid-cols-2 gap-3">
            <Box label="الدعم الأول (S1)" val={sr?.support1 != null ? sr.support1.toFixed(2) : '—'} />
            <Box label="الدعم الثاني (S2)" val={sr?.support2 != null ? sr.support2.toFixed(2) : '—'} />
            <Box label="المقاومة الأولى (R1)" val={sr?.resistance1 != null ? sr.resistance1.toFixed(2) : '—'} />
            <Box label="المقاومة الثانية (R2)" val={sr?.resistance2 != null ? sr.resistance2.toFixed(2) : '—'} />
          </div>
        </div>

        <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
          <h2 className="text-lg font-extrabold mb-4">قائمة الفحص قبل الشراء (Pre-Buy Checklist)</h2>
          <div className="flex flex-col gap-2.5">
            {checklist.map((item) => (
              <div key={item.label} className="flex items-center justify-between gap-3 p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
                <div className="flex items-center gap-2">
                  {item.ok ? (
                    <CheckCircle2 className="w-4 h-4 text-[var(--good)] flex-shrink-0" />
                  ) : (
                    <XCircle className="w-4 h-4 text-[var(--ink-muted)] flex-shrink-0" />
                  )}
                  <strong className="text-[13.5px]">{item.label}</strong>
                </div>
                <span className="text-[12px] text-[var(--ink-muted)]">{item.detail}</span>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}

function Box({ label, val }: { label: string; val: string }) {
  return (
    <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
      <span className="block text-[11.5px] text-[var(--ink-muted)] mb-0.5">{label}</span>
      <strong className="num-ltr text-[17px] font-extrabold">{val}</strong>
    </div>
  );
}
