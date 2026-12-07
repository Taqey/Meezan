'use client';

import React, { useEffect, useState } from 'react';
import dynamic from 'next/dynamic';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { Check, ChevronLeft, Minus, Trash2 } from 'lucide-react';
import {
  AnimatedCalculatorIcon,
  AnimatedHeartIcon,
  AnimatedPieChartIcon,
  AnimatedShieldCheckIcon,
} from '@/components/AnimatedIcons';

const PortfolioOptimizer = dynamic(
  () => import('@/components/tools/PortfolioOptimizer').then((m) => m.PortfolioOptimizer),
  {
    ssr: false,
    loading: () => (
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8 text-center text-[14px] text-[var(--ink-muted)]">
        جاري تحميل محرك تحسين المحفظة...
      </div>
    ),
  }
);
import {
  CRITERION_EXPLAINERS,
  FAISAL_SUB_ROW,
  PURIFICATION_APPROACHES,
  SCHOLARS_DEBT_MAX,
  SHARIAH_STANDARDS,
  computePurificationByApproach,
  type PurificationApproachId,
} from '@/lib/shariah-data';

type ToolsTab = 'purification' | 'optimizer' | 'shariah' | 'favorites';
const FAV_KEY = 'meezan_fav_symbols';

export default function ToolsPage() {
  const [tab, setTab] = useState<ToolsTab>('purification');
  const [hoveredTab, setHoveredTab] = useState<ToolsTab | null>(null);

  // Purification state
  const [approach, setApproach] = useState<PurificationApproachId>('dividends-only');
  const [shares, setShares] = useState(1000);
  const [dividend, setDividend] = useState(2.5);
  const [capitalGain, setCapitalGain] = useState(0);
  const [impurePct, setImpurePct] = useState(2.4);
  const [annualImpurePerShare, setAnnualImpurePerShare] = useState(0.15);
  const [holdingDays, setHoldingDays] = useState(365);

  const [favs, setFavs] = useState<string[]>([]);

  useEffect(() => {
    try {
      const paramTab = new URLSearchParams(window.location.search).get('tab');
      if (
        paramTab === 'purification' ||
        paramTab === 'optimizer' ||
        paramTab === 'shariah' ||
        paramTab === 'favorites'
      ) {
        setTab(paramTab);
      }
      const raw = localStorage.getItem(FAV_KEY);
      if (raw) setFavs(JSON.parse(raw));
    } catch {
      // ignore
    }
  }, []);

  const result = computePurificationByApproach({
    approach,
    shares,
    dividendPerShare: dividend,
    capitalGain,
    impurePct,
    annualImpurePerShare,
    holdingDays,
  });

  const activeApproachMeta =
    PURIFICATION_APPROACHES.find((a) => a.id === approach) ?? PURIFICATION_APPROACHES[0];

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
          احسب مبلغ التطهير بدقة حسب المنهج المعتمد، وراجع جدول المعايير الشرعية، وتابع قائمة أسهمك المفضلة.
        </p>
      </header>

      <div className="inline-flex flex-wrap gap-1 p-1 rounded-2xl bg-[var(--surface)] border border-[var(--border)] mb-7">
        {(
          [
            { id: 'purification', label: 'حاسبة التطهير', icon: AnimatedCalculatorIcon },
            { id: 'optimizer', label: 'تكوين المحفظة (SIM / CCM)', icon: AnimatedPieChartIcon },
            { id: 'shariah', label: 'المعايير الشرعية', icon: AnimatedShieldCheckIcon },
            { id: 'favorites', label: `المفضلة (${favs.length})`, icon: AnimatedHeartIcon },
          ] as const
        ).map((t) => {
          const Icon = t.icon;
          const active = tab === t.id;
          const hovered = hoveredTab === t.id;
          return (
            <button
              key={t.id}
              type="button"
              onMouseEnter={() => setHoveredTab(t.id)}
              onMouseLeave={() => setHoveredTab(null)}
              onClick={() => setTab(t.id)}
              className={`relative inline-flex items-center gap-1.5 px-4 py-2 rounded-xl text-[13.5px] font-bold cursor-pointer ${
                active ? 'text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
              }`}
            >
              {active && (
                <motion.span
                  layoutId="tools-tab-pill"
                  transition={{ type: 'spring', stiffness: 380, damping: 30 }}
                  className="absolute inset-0 rounded-xl bg-[var(--accent)]"
                />
              )}
              <Icon hovered={hovered} active={active} className="w-4 h-4 relative z-10" />
              <span className="relative z-10">{t.label}</span>
            </button>
          );
        })}
      </div>

      {tab === 'purification' && (
        <div className="flex flex-col gap-6">
          {/* Approach Selector */}
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5">
            <div className="flex flex-wrap items-center justify-between gap-3 mb-3">
              <div>
                <h2 className="text-[15px] font-extrabold m-0">اختر منهج حساب التطهير</h2>
                <p className="text-[12.5px] text-[var(--ink-muted)] m-0 mt-0.5">
                  {activeApproachMeta.summaryAr}
                </p>
              </div>
              <div className="inline-flex flex-wrap gap-1.5 p-1 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                {PURIFICATION_APPROACHES.map((item) => (
                  <button
                    key={item.id}
                    type="button"
                    onClick={() => setApproach(item.id)}
                    className={`px-3.5 py-1.5 rounded-xl text-[12.5px] font-bold cursor-pointer ${
                      approach === item.id
                        ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                        : 'text-[var(--ink-secondary)]'
                    }`}
                  >
                    {item.shortLabel}
                  </button>
                ))}
              </div>
            </div>
          </div>

          {/* Calculator Grid */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col gap-4">
              <h2 className="text-lg font-extrabold m-0">بيانات التوزيع أو الحيازة</h2>

              <div>
                <label className="block text-[13px] font-bold mb-1">عدد الأسهم / الوثائق</label>
                <input
                  type="number"
                  min={0}
                  value={shares}
                  onChange={(e) => setShares(Number(e.target.value || 0))}
                  className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                />
              </div>

              {approach !== 'ownership' ? (
                <>
                  <div>
                    <label className="block text-[13px] font-bold mb-1">التوزيع النقدي للسهم (ج.م)</label>
                    <input
                      type="number"
                      min={0}
                      step="0.1"
                      value={dividend}
                      onChange={(e) => setDividend(Number(e.target.value || 0))}
                      className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                    />
                  </div>

                  {approach === 'received-profits' && (
                    <div>
                      <label className="block text-[13px] font-bold mb-1">الربح الرأسمالي المحقق عند البيع (ج.م)</label>
                      <input
                        type="number"
                        min={0}
                        step="50"
                        value={capitalGain}
                        onChange={(e) => setCapitalGain(Number(e.target.value || 0))}
                        className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                      />
                    </div>
                  )}

                  <div>
                    <label className="block text-[13px] font-bold mb-1">نسبة التطهير / الإيراد المختلط (%)</label>
                    <input
                      type="number"
                      min={0}
                      max={100}
                      step="0.1"
                      value={impurePct}
                      onChange={(e) => setImpurePct(Number(e.target.value || 0))}
                      className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                    />
                  </div>
                </>
              ) : (
                <>
                  <div>
                    <label className="block text-[13px] font-bold mb-1">نصيب السهم السنوي من الإيراد المحظور (ج.م)</label>
                    <input
                      type="number"
                      min={0}
                      step="0.01"
                      value={annualImpurePerShare}
                      onChange={(e) => setAnnualImpurePerShare(Number(e.target.value || 0))}
                      className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                    />
                  </div>
                  <div>
                    <label className="block text-[13px] font-bold mb-1">عدد أيام الحيازة خلال السنة (1 – 365)</label>
                    <input
                      type="number"
                      min={1}
                      max={365}
                      value={holdingDays}
                      onChange={(e) => setHoldingDays(Number(e.target.value || 0))}
                      className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                    />
                  </div>
                </>
              )}
            </div>

            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 flex flex-col justify-center">
              <span className="text-[13px] font-bold text-[var(--accent)]">المبلغ الواجب إخراجه للتطهير</span>
              <div className="num-ltr text-4xl font-extrabold text-[var(--accent)] my-2">
                {result.purificationAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP
              </div>
              <p className="text-[12.5px] text-[var(--ink-muted)] m-0 mb-3">
                المعادلة: {result.formulaLabel}
              </p>

              {approach !== 'ownership' ? (
                <div className="mt-2 pt-4 border-t border-[var(--border)] flex flex-col gap-2 text-[14px]">
                  <div className="flex justify-between">
                    <span>إجمالي التوزيعات النقدية</span>
                    <strong className="num-ltr">{result.grossDividends.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP</strong>
                  </div>
                  {approach === 'received-profits' && (
                    <div className="flex justify-between">
                      <span>الوعاء الخاضع للتطهير (توزيعات + ربح رأسمالي)</span>
                      <strong className="num-ltr">{result.totalBase.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP</strong>
                    </div>
                  )}
                  <div className="flex justify-between">
                    <span>الصافي الحلال لك</span>
                    <strong className="num-ltr text-[var(--good)]">{result.netHalal.toLocaleString('en-US', { minimumFractionDigits: 2 })} EGP</strong>
                  </div>
                </div>
              ) : (
                <div className="mt-2 pt-4 border-t border-[var(--border)] text-[13px] text-[var(--ink-secondary)]">
                  يُخرج هذا المبلغ عن فترة حيازة <strong className="num-ltr">{Math.min(365, Math.max(0, holdingDays))}</strong> يوماً لعدد <strong className="num-ltr">{shares.toLocaleString('en-US')}</strong> سهم بغض النظر عن الربح أو الخسارة.
                </div>
              )}
            </div>
          </div>

          {/* Purification Approaches Comparison Table */}
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <h2 className="text-lg font-extrabold m-0 mb-1">مقارنة مناهج التطهير المعتمدة</h2>
            <p className="text-[13px] text-[var(--ink-muted)] m-0 mb-4">
              اضغط على أي منهج لتطبيقه مباشرة في الحاسبة أعلاه.
            </p>
            <div className="overflow-x-auto">
              <table className="w-full border-collapse text-[13.5px]">
                <thead>
                  <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
                    <th className="py-3 px-4 text-start">المنهج</th>
                    <th className="py-3 px-4 text-start">الجهات المعتمدة</th>
                    <th className="py-3 px-4 text-center">يشمل التوزيعات</th>
                    <th className="py-3 px-4 text-center">يشمل الربح الرأسمالي</th>
                    <th className="py-3 px-4 text-start">المعادلة</th>
                  </tr>
                </thead>
                <tbody>
                  {PURIFICATION_APPROACHES.map((row) => (
                    <tr
                      key={row.id}
                      onClick={() => setApproach(row.id)}
                      className={`border-b border-[var(--border)] cursor-pointer transition-colors ${
                        approach === row.id ? 'bg-[var(--accent-soft)]' : 'hover:bg-[var(--bg)]'
                      }`}
                    >
                      <td className="py-3 px-4 font-extrabold">{row.titleAr}</td>
                      <td className="py-3 px-4 text-[var(--ink-secondary)]">{row.bodies.join(' · ')}</td>
                      <td className="py-3 px-4 text-center">
                        {row.includesDividends ? (
                          <Check className="w-4 h-4 text-[var(--good)] inline" />
                        ) : (
                          <Minus className="w-4 h-4 text-[var(--ink-muted)] inline" />
                        )}
                      </td>
                      <td className="py-3 px-4 text-center">
                        {row.includesCapitalGain ? (
                          <Check className="w-4 h-4 text-[var(--good)] inline" />
                        ) : (
                          <Minus className="w-4 h-4 text-[var(--ink-muted)] inline" />
                        )}
                      </td>
                      <td className="py-3 px-4 text-[12.5px] text-[var(--ink-secondary)]">{row.formulaAr}</td>
                    </tr>
                  ))}
                  <tr className="border-b-0 bg-[var(--bg)]/60">
                    <td className="py-3 px-4 font-extrabold">{FAISAL_SUB_ROW.titleAr}</td>
                    <td className="py-3 px-4 text-[var(--ink-secondary)]">{FAISAL_SUB_ROW.bodies.join(' · ')}</td>
                    <td className="py-3 px-4 text-center">
                      <Check className="w-4 h-4 text-[var(--good)] inline" />
                    </td>
                    <td className="py-3 px-4 text-center">
                      <Check className="w-4 h-4 text-[var(--good)] inline" />
                    </td>
                    <td className="py-3 px-4 text-[12.5px] text-[var(--ink-secondary)]">{FAISAL_SUB_ROW.formulaAr}</td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>
      )}

      {tab === 'optimizer' && <PortfolioOptimizer />}

      {tab === 'shariah' && (
        <div className="flex flex-col gap-6">
          {/* 5-Standard Comparison Table */}
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
              <div>
                <h2 className="text-lg font-extrabold m-0">حدود المعايير الشرعية الخمسة</h2>
                <p className="text-[13px] text-[var(--ink-muted)] m-0 mt-0.5">
                  مقارنة كمية لنسب الفحص المالي المعتمدة لدى أبرز الهيئات والمؤشرات الإسلامية.
                </p>
              </div>
              <span className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--accent-soft)] text-[var(--accent)]">
                {SHARIAH_STANDARDS.length} معايير مؤسسية + فتاوى علماء أفراد
              </span>
            </div>

            <div className="overflow-x-auto">
              <table className="w-full border-collapse text-[13.5px]" aria-label="جدول مقارنة المعايير الشرعية">
                <thead>
                  <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
                    <th scope="col" className="py-3 px-4 text-start">المعيار Standard</th>
                    <th scope="col" className="py-3 px-4 text-center">نسبة الإيرادات المحرمة</th>
                    <th scope="col" className="py-3 px-4 text-center">نسبة القروض</th>
                    <th scope="col" className="py-3 px-4 text-center">نسبة الاستثمارات المحرمة</th>
                    <th scope="col" className="py-3 px-4 text-center">نسبة السيولة النقدية</th>
                  </tr>
                </thead>
                <tbody>
                  {SHARIAH_STANDARDS.map((s) => (
                    <tr key={s.id} className="border-b border-[var(--border)]">
                      <td className="py-3.5 px-4">
                        <strong className="block font-extrabold">{s.nameAr}</strong>
                        <span className="text-[11.5px] text-[var(--ink-muted)]">
                          {s.nameEn} · {s.subtitleAr}
                        </span>
                      </td>
                      <td className="py-3.5 px-4 text-center">
                        <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] font-bold text-[12.5px]">
                          ≤ {s.prohibitedRevenueMax}%
                        </span>
                      </td>
                      <td className="py-3.5 px-4 text-center">
                        <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] font-bold text-[12.5px]">
                          ≤ {s.debtMax}%
                        </span>
                      </td>
                      <td className="py-3.5 px-4 text-center">
                        <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] font-bold text-[12.5px]">
                          ≤ {s.prohibitedInvestmentsMax}%
                        </span>
                      </td>
                      <td className="py-3.5 px-4 text-center">
                        <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] font-bold text-[12.5px]">
                          ≤ {s.cashMax}%
                        </span>
                      </td>
                    </tr>
                  ))}
                  <tr className="bg-[var(--bg)]/60">
                    <td className="py-3.5 px-4">
                      <strong className="block font-extrabold">فتاوى علماء أفراد</strong>
                      <span className="text-[11.5px] text-[var(--ink-muted)]">
                        Individual scholars · اجتهادات فردية — غير معتمدة لدى معظم المؤسسات
                      </span>
                    </td>
                    <td className="py-3.5 px-4 text-center text-[var(--ink-muted)]">—</td>
                    <td className="py-3.5 px-4 text-center">
                      <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--gold)]/15 text-[var(--gold)] font-bold text-[12.5px]">
                        ≤ {SCHOLARS_DEBT_MAX}%
                      </span>
                    </td>
                    <td className="py-3.5 px-4 text-center text-[var(--ink-muted)]">—</td>
                    <td className="py-3.5 px-4 text-center text-[var(--ink-muted)]">—</td>
                  </tr>
                </tbody>
              </table>
            </div>

            <p className="text-[12.5px] text-[var(--ink-muted)] mt-4 mb-0">
              فتاوى علماء أفراد تُجيز الاستثمار في الشركات التي تصل مديونيتها إلى {SCHOLARS_DEBT_MAX}%، وهي غير معتمدة لدى معظم المؤسسات المالية الإسلامية.
            </p>
          </div>

          {/* 4 Explainer Cards */}
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {CRITERION_EXPLAINERS.map((item) => (
              <div key={item.en} className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-6">
                <span className="px-3 py-1 rounded-full text-[11.5px] font-bold bg-[var(--accent-soft)] text-[var(--accent)]">
                  {item.en}
                </span>
                <h2 className="text-lg font-extrabold mt-3 mb-1.5">{item.ar}</h2>
                <p className="text-[14px] text-[var(--ink-secondary)] m-0">{item.formula}</p>
              </div>
            ))}
          </div>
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
