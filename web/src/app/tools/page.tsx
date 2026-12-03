'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { Calculator, ChevronLeft, Heart, PieChart, ShieldCheck, Trash2 } from 'lucide-react';
import { computePurification } from '@/lib/finance-engine';
import { PortfolioOptimizer } from '@/components/tools/PortfolioOptimizer';

type ToolsTab = 'purification' | 'optimizer' | 'shariah' | 'favorites';
const FAV_KEY = 'meezan_fav_symbols';

export default function ToolsPage() {
  const [tab, setTab] = useState<ToolsTab>('purification');
  const [shares, setShares] = useState(1000);
  const [dividend, setDividend] = useState(2.5);
  const [impurePct, setImpurePct] = useState(2.4);
  const [favs, setFavs] = useState<string[]>([]);

  useEffect(() => {
    try {
      const raw = localStorage.getItem(FAV_KEY);
      if (raw) setFavs(JSON.parse(raw));
    } catch {
      // ignore
    }
  }, []);

  const result = computePurification(shares, dividend, impurePct);

  const removeFav = (ticker: string) => {
    const next = favs.filter((f) => f !== ticker);
    setFavs(next);
    localStorage.setItem(FAV_KEY, JSON.stringify(next));
  };

  return (
    <div className="max-w-[1240px] mx-auto px-4 sm:px-6 py-9">
      <header className="mb-6">
        <h1 className="text-[clamp(26px,3.2vw,36px)] font-extrabold m-0 mb-2">أدوات المستثمر والشرعية</h1>
        <p className="text-[15px] text-[var(--ink-secondary)] m-0">
          احسب مبلغ التطهير بدقة، وراجع الضوابط الشرعية المعتمدة، وتابع قائمة أسهمك المفضلة.
        </p>
      </header>

      <div className="inline-flex flex-wrap gap-1 p-1 rounded-2xl bg-[var(--surface)] border border-[var(--border)] mb-7">
        {(
          [
            { id: 'purification', label: 'حاسبة التطهير', icon: Calculator },
            { id: 'optimizer', label: 'تكوين المحفظة (SIM / CCM)', icon: PieChart },
            { id: 'shariah', label: 'المعايير الشرعية', icon: ShieldCheck },
            { id: 'favorites', label: `المفضلة (${favs.length})`, icon: Heart },
          ] as const
        ).map((t) => {
          const Icon = t.icon;
          const active = tab === t.id;
          return (
            <button
              key={t.id}
              type="button"
              onClick={() => setTab(t.id)}
              className={`relative inline-flex items-center gap-1.5 px-4 py-2 rounded-xl text-[13.5px] font-bold cursor-pointer ${
                active ? 'text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)]'
              }`}
            >
              {active && (
                <motion.span
                  layoutId="tools-tab-pill"
                  transition={{ type: 'spring', stiffness: 380, damping: 30 }}
                  className="absolute inset-0 rounded-xl bg-[var(--accent)]"
                />
              )}
              <Icon className="w-4 h-4 relative z-10" />
              <span className="relative z-10">{t.label}</span>
            </button>
          );
        })}
      </div>

      {tab === 'purification' && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-4">
            <h2 className="text-lg font-extrabold m-0">بيانات التوزيع أو الربح</h2>
            <div>
              <label className="block text-[13px] font-bold mb-1">عدد الأسهم / الوثائق</label>
              <input type="number" min={0} value={shares} onChange={(e) => setShares(Number(e.target.value || 0))} className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
            </div>
            <div>
              <label className="block text-[13px] font-bold mb-1">التوزيع النقدي للسهم (ج.م)</label>
              <input type="number" min={0} step="0.1" value={dividend} onChange={(e) => setDividend(Number(e.target.value || 0))} className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
            </div>
            <div>
              <label className="block text-[13px] font-bold mb-1">نسبة الإيراد المختلط (%)</label>
              <input type="number" min={0} max={100} step="0.1" value={impurePct} onChange={(e) => setImpurePct(Number(e.target.value || 0))} className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
            </div>
          </div>

          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col justify-center">
            <span className="text-[13px] font-bold text-[var(--accent)]">المبلغ الواجب إخراجه للتطهير</span>
            <div className="num-ltr text-4xl font-extrabold text-[var(--accent)] my-2">
              {result.purificationAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP
            </div>
            <div className="mt-5 pt-4 border-t border-[var(--border)] flex flex-col gap-2 text-[14px]">
              <div className="flex justify-between">
                <span>إجمالي التوزيع</span>
                <strong className="num-ltr">{result.grossDividend.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP</strong>
              </div>
              <div className="flex justify-between">
                <span>الصافي الحلال لك</span>
                <strong className="num-ltr text-[var(--good)]">{result.netHalal.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP</strong>
              </div>
            </div>
          </div>
        </div>
      )}

      {tab === 'optimizer' && <PortfolioOptimizer />}

      {tab === 'shariah' && (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {[
            { tag: 'النشاط الأساسي', title: 'نقاء النشاط التجاري', desc: 'ألا يكون النشاط الأساسي للشركة محرماً (البنوك الربوية، التأمين التجاري، الخمور، القمار).' },
            { tag: 'حد الديون', title: 'الديون الربوية أقل من 30%', desc: 'ألا تتجاوز القروض والتمويلات ذات الفائدة 30% من إجمالي القيمة السوقية أو الأصول.' },
            { tag: 'الإيداعات الربوية', title: 'الأرصدة والسندات أقل من 30%', desc: 'ألا تتجاوز الإيداعات البنكية ذات الفائدة والسندات 30% من الأصول.' },
            { tag: 'الإيراد المختلط', title: 'الإيراد غير المتوافق أقل من 5%', desc: 'ألا يتجاوز الإيراد الثانوي المختلط 5% من إجمالي الإيرادات مع تطهير نسبته من الأرباح.' },
          ].map((item) => (
            <div key={item.title} className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <span className="px-3 py-1 rounded-full text-[11.5px] font-bold bg-[var(--accent-soft)] text-[var(--accent)]">
                {item.tag}
              </span>
              <h2 className="text-lg font-extrabold mt-3 mb-1.5">{item.title}</h2>
              <p className="text-[14px] text-[var(--ink-secondary)] m-0">{item.desc}</p>
            </div>
          ))}
        </div>
      )}

      {tab === 'favorites' && (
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
                    <button type="button" onClick={() => removeFav(sym)} className="text-[var(--bad)] p-1.5 cursor-pointer" aria-label="حذف">
                      <Trash2 className="w-4 h-4" />
                    </button>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      )}
    </div>
  );
}
