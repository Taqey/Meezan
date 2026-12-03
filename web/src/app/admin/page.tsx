'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import {
  BookOpen,
  Database,
  Layers,
  LogOut,
  PiggyBank,
  RefreshCw,
  Save,
  Search,
  SlidersHorizontal,
  Upload,
} from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { apiFetch } from '@/lib/api';
import { BrandMark } from '@/components/BrandMark';

type AdminTab = 'stocks' | 'funds' | 'ops' | 'learn' | 'settings';

interface StockSearchItem {
  id: number;
  ticker: string;
  nameAr?: string;
  nameEn?: string;
  isActive?: boolean;
  sectorId?: number | null;
}

interface FundSearchItem {
  id: number;
  nameAr: string;
  nameEn?: string;
  descriptionAr?: string;
  isIslamic?: boolean;
  isFeatured?: boolean;
  managementFee?: number | null;
}

interface SystemSettingItem {
  key: string;
  value: string;
  category?: string;
  descriptionAr?: string;
}

interface LearnRow {
  id: number;
  slug: string;
  trackTitleAr: string;
  titleAr: string;
}

export default function AdminPage() {
  const { user, loading, isAdmin, logout } = useAuth();
  const [tab, setTab] = useState<AdminTab>('stocks');
  const [statusMsg, setStatusMsg] = useState('');

  // Stocks Editor
  const [stockQ, setStockQ] = useState('');
  const [stockResults, setStockResults] = useState<StockSearchItem[]>([]);
  const [selectedStock, setSelectedStock] = useState<StockSearchItem | null>(null);
  const [marketPatch, setMarketPatch] = useState({ closingPrice: '', fairValue: '', peRatio: '', pbRatio: '', eps: '' });
  const [bulkPegJson, setBulkPegJson] = useState('[\n  { "ticker": "COMI", "earningsGrowthRate": 22.5, "epsGrowthRate": 24.0 }\n]');

  // Funds Editor
  const [fundQ, setFundQ] = useState('');
  const [fundResults, setFundResults] = useState<FundSearchItem[]>([]);
  const [selectedFund, setSelectedFund] = useState<FundSearchItem | null>(null);

  // Settings Editor
  const [settings, setSettings] = useState<SystemSettingItem[]>([]);
  const [newSetting, setNewSetting] = useState({ key: '', value: '', category: 'assistant', descriptionAr: '' });
  const [rfNet, setRfNet] = useState('20.0');
  const [rfGross, setRfGross] = useState('25.0');

  // Learn Editor
  const [learnRows, setLearnRows] = useState<LearnRow[]>([]);
  const [newLesson, setNewLesson] = useState({
    slug: '',
    trackKey: 'basics',
    trackTitleAr: 'المسار 1: أساسيات الفلوس في مصر',
    trackOrder: 1,
    lessonOrder: 2,
    titleAr: '',
    summaryAr: '',
    contentMarkdown: '',
  });

  useEffect(() => {
    if (!isAdmin) return;
    if (tab === 'settings') {
      apiFetch<SystemSettingItem[]>('/api/admin/settings', { auth: true })
        .then((rows) => {
          setSettings(rows);
          const net = rows.find((r) => r.key === 'PUBLIC_RISK_FREE_RATE_NET')?.value;
          const gross = rows.find((r) => r.key === 'PUBLIC_RISK_FREE_RATE_GROSS')?.value;
          if (net) setRfNet(net);
          if (gross) setRfGross(gross);
        })
        .catch(() => {});
    } else if (tab === 'learn') {
      apiFetch<LearnRow[]>('/api/admin/learn', { auth: true })
        .then(setLearnRows)
        .catch(() => {});
    }
  }, [tab, isAdmin]);

  if (loading) {
    return <div className="min-h-screen grid place-items-center bg-[var(--bg)]">جاري التحقق من الصلاحيات...</div>;
  }

  if (!user || !isAdmin) {
    return (
      <div className="min-h-screen grid place-items-center bg-[var(--bg)] p-6">
        <div className="max-w-md w-full rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8 text-center">
          <h1 className="text-xl font-extrabold mb-2">منطقة الإدارة المحمية</h1>
          <p className="text-[14px] text-[var(--ink-secondary)] mb-5">
            هذه اللوحة مخصصة لحسابات الإدارة (`Role: Admin`) فقط.
          </p>
          <Link
            href="/login"
            className="inline-block px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold no-underline"
          >
            تسجيل الدخول بحساب الإدارة
          </Link>
        </div>
      </div>
    );
  }

  const searchStocks = async () => {
    const res = await apiFetch<StockSearchItem[]>(
      `/api/admin/stocks-management/search?q=${encodeURIComponent(stockQ)}`,
      { auth: true }
    );
    setStockResults(res || []);
  };

  const saveStockFull = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedStock) return;
    setStatusMsg('');
    try {
      await apiFetch(`/api/admin/stocks-management/${selectedStock.id}`, {
        method: 'PATCH',
        auth: true,
        body: JSON.stringify({
          ticker: selectedStock.ticker,
          nameAr: selectedStock.nameAr,
          nameEn: selectedStock.nameEn,
          isActive: selectedStock.isActive,
        }),
      });
      const body: Record<string, number> = {};
      if (marketPatch.closingPrice) body.closingPrice = Number(marketPatch.closingPrice);
      if (marketPatch.fairValue) body.fairValue = Number(marketPatch.fairValue);
      if (marketPatch.peRatio) body.peRatio = Number(marketPatch.peRatio);
      if (marketPatch.pbRatio) body.pbRatio = Number(marketPatch.pbRatio);
      if (marketPatch.eps) body.eps = Number(marketPatch.eps);
      if (Object.keys(body).length > 0) {
        await apiFetch(`/api/admin/market-data/${encodeURIComponent(selectedStock.ticker)}`, {
          method: 'PATCH',
          auth: true,
          body: JSON.stringify(body),
        });
      }
      setStatusMsg(`تم حفظ تعديلات السهم ${selectedStock.ticker} بنجاح.`);
    } catch (err) {
      setStatusMsg(err instanceof Error ? err.message : 'تعذر الحفظ.');
    }
  };

  const importGrowthPeg = async () => {
    setStatusMsg('');
    try {
      const parsed = JSON.parse(bulkPegJson);
      const res = await apiFetch<{ updated: number }>('/api/admin/stocks-management/growth-peg/import', {
        method: 'POST',
        auth: true,
        body: JSON.stringify(parsed),
      });
      setStatusMsg(`تم تحديث النمو و PEG Ratio لـ ${res.updated} سهم بنجاح.`);
    } catch (err) {
      setStatusMsg(err instanceof Error ? err.message : 'تأكد من صحة صيغة JSON.');
    }
  };

  const syncGrowthPegFromSws = async () => {
    setStatusMsg('جارٍ مزامنة بيانات النمو و PEG من Simply Wall St...');
    try {
      const res = await apiFetch<{ updated: number; fetched: number }>(
        '/api/admin/stocks-management/growth-peg/sync',
        { method: 'POST', auth: true }
      );
      setStatusMsg(`تم سحب ${res.fetched} سهم وتحديث Growth & PEG لـ ${res.updated} سهم بنجاح.`);
    } catch (err) {
      setStatusMsg(err instanceof Error ? err.message : 'تعذر المزامنة من Simply Wall St.');
    }
  };

  const searchFunds = async () => {
    const res = await apiFetch<{ items?: FundSearchItem[] }>(
      `/api/admin/funds/funds?search=${encodeURIComponent(fundQ)}&page=1&pageSize=20`,
      { auth: true }
    );
    setFundResults(res?.items || []);
  };

  const saveFund = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedFund) return;
    try {
      await apiFetch(`/api/admin/funds/funds/${selectedFund.id}`, {
        method: 'PATCH',
        auth: true,
        body: JSON.stringify({
          nameAr: selectedFund.nameAr,
          nameEn: selectedFund.nameEn,
          descriptionAr: selectedFund.descriptionAr,
          isIslamic: selectedFund.isIslamic,
          isFeatured: selectedFund.isFeatured,
          managementFee: selectedFund.managementFee,
        }),
      });
      setStatusMsg(`تم حفظ تعديلات الصندوق "${selectedFund.nameAr}".`);
    } catch (err) {
      setStatusMsg(err instanceof Error ? err.message : 'تعذر حفظ الصندوق.');
    }
  };

  const runOp = async (path: string, label: string) => {
    setStatusMsg(`جاري تنفيذ: ${label}...`);
    try {
      await apiFetch(path, { method: 'POST', auth: true, body: '{}' });
      setStatusMsg(`تم تنفيذ "${label}" بنجاح.`);
    } catch (err) {
      setStatusMsg(err instanceof Error ? err.message : 'تعذر التنفيذ.');
    }
  };

  const saveSetting = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await apiFetch('/api/admin/settings', {
        method: 'PUT',
        auth: true,
        body: JSON.stringify(newSetting),
      });
      const list = await apiFetch<SystemSettingItem[]>('/api/admin/settings', { auth: true });
      setSettings(list);
      setNewSetting({ key: '', value: '', category: 'assistant', descriptionAr: '' });
      setStatusMsg('تم حفظ الثابت وتحديثه في النظام.');
    } catch (err) {
      setStatusMsg(err instanceof Error ? err.message : 'تعذر حفظ الثابت.');
    }
  };

  const saveRiskFreeRates = async (e: React.FormEvent) => {
    e.preventDefault();
    setStatusMsg('');
    try {
      await apiFetch('/api/admin/settings', {
        method: 'PUT',
        auth: true,
        body: JSON.stringify({
          key: 'PUBLIC_RISK_FREE_RATE_NET',
          value: rfNet,
          description: 'العائد الخالي من المخاطر صافي بعد الضريبة (أذون الخزانة)',
        }),
      });
      await apiFetch('/api/admin/settings', {
        method: 'PUT',
        auth: true,
        body: JSON.stringify({
          key: 'PUBLIC_RISK_FREE_RATE_GROSS',
          value: rfGross,
          description: 'العائد الخالي من المخاطر قبل الضريبة (أذون الخزانة)',
        }),
      });
      localStorage.setItem(
        'meezan_rf_settings',
        JSON.stringify({ net: Number(rfNet) || 20, gross: Number(rfGross) || 25 })
      );
      const list = await apiFetch<SystemSettingItem[]>('/api/admin/settings', { auth: true });
      setSettings(list);
      setStatusMsg(`تم تحديث العائد الخالي من المخاطر (${rfNet}% صافي · ${rfGross}% قبل الضريبة) بنجاح.`);
    } catch (err) {
      setStatusMsg(err instanceof Error ? err.message : 'تعذر حفظ العائد الخالي من المخاطر.');
    }
  };

  const createLesson = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await apiFetch('/api/admin/learn', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({ ...newLesson, isPublished: true }),
      });
      const list = await apiFetch<LearnRow[]>('/api/admin/learn', { auth: true });
      setLearnRows(list);
      setStatusMsg('تمت إضافة الدرس بنجاح.');
    } catch (err) {
      setStatusMsg(err instanceof Error ? err.message : 'تعذر إضافة الدرس.');
    }
  };

  return (
    <div className="min-h-screen flex flex-col lg:flex-row bg-[var(--bg)]">
      {/* Executive Dark Sidebar */}
      <aside className="lg:w-72 bg-[#0b1320] text-[#e2e8f0] p-5 flex flex-col justify-between border-l border-white/10">
        <div>
          <div className="pb-4 mb-5 border-b border-white/10">
            <BrandMark />
            <span className="block text-[11.5px] text-[#10b981] font-bold mt-2">مركز القيادة الإداري</span>
          </div>

          <nav className="flex flex-col gap-1.5">
            {(
              [
                { id: 'stocks', label: 'الأسهم الشاملة + PEG', icon: Layers },
                { id: 'funds', label: 'الصناديق الاستثمارية', icon: PiggyBank },
                { id: 'ops', label: 'السحب والعمليات', icon: Database },
                { id: 'learn', label: 'دروس الأكاديمية', icon: BookOpen },
                { id: 'settings', label: 'ثوابت المساعد والنظام', icon: SlidersHorizontal },
              ] as const
            ).map((item) => {
              const Icon = item.icon;
              const active = tab === item.id;
              return (
                <button
                  key={item.id}
                  type="button"
                  onClick={() => setTab(item.id)}
                  className={`flex items-center gap-2.5 px-3.5 py-2.5 rounded-xl text-[13.5px] font-bold text-start cursor-pointer transition-colors ${
                    active ? 'bg-[#10b981]/20 text-[#34d399]' : 'text-[#cbd5e1] hover:bg-white/[0.06]'
                  }`}
                >
                  <Icon className="w-4 h-4" />
                  <span>{item.label}</span>
                </button>
              );
            })}
          </nav>
        </div>

        <div className="pt-4 border-t border-white/10 flex flex-col gap-2">
          <Link href="/" className="px-3 py-2 rounded-xl text-[13px] text-[#94a3b8] no-underline hover:text-white">
            العودة للموقع العام
          </Link>
          <button
            type="button"
            onClick={logout}
            className="flex items-center gap-2 px-3 py-2 rounded-xl text-[13px] text-[#f87171] hover:bg-red-500/10 cursor-pointer"
          >
            <LogOut className="w-4 h-4" />
            <span>تسجيل الخروج</span>
          </button>
        </div>
      </aside>

      {/* Main Command Workspace */}
      <main className="flex-1 p-5 sm:p-8 max-w-5xl">
        {statusMsg && (
          <div className="mb-5 px-4 py-3 rounded-xl bg-[var(--accent-soft)] border border-[var(--accent)] text-[var(--accent)] font-bold text-[13.5px]">
            {statusMsg}
          </div>
        )}

        {tab === 'stocks' && (
          <div className="flex flex-col gap-6">
            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <h1 className="text-xl font-extrabold mb-4">البحث وتعديل أي سهم بالكامل</h1>
              <div className="flex gap-2 mb-4">
                <input
                  value={stockQ}
                  onChange={(e) => setStockQ(e.target.value)}
                  placeholder="ابحث برمز السهم أو اسمه (مثال: COMI)..."
                  className="flex-1 px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[14px]"
                />
                <button type="button" onClick={searchStocks} className="px-5 py-2.5 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold inline-flex items-center gap-1.5 cursor-pointer">
                  <Search className="w-4 h-4" />
                  <span>بحث</span>
                </button>
              </div>

              {stockResults.length > 0 && (
                <div className="flex flex-wrap gap-2 mb-4">
                  {stockResults.map((s) => (
                    <button
                      key={s.id}
                      type="button"
                      onClick={() => setSelectedStock(s)}
                      className={`px-3 py-1.5 rounded-xl border text-[12.5px] font-bold cursor-pointer ${
                        selectedStock?.id === s.id ? 'border-[var(--accent)] bg-[var(--accent-soft)]' : 'border-[var(--border)] bg-[var(--bg)]'
                      }`}
                    >
                      <span className="num-ltr">{s.ticker}</span> — {s.nameAr}
                    </button>
                  ))}
                </div>
              )}

              {selectedStock && (
                <form onSubmit={saveStockFull} className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-4 border-t border-[var(--border)]">
                  <input value={selectedStock.ticker} onChange={(e) => setSelectedStock({ ...selectedStock, ticker: e.target.value })} placeholder="Ticker" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={selectedStock.nameAr || ''} onChange={(e) => setSelectedStock({ ...selectedStock, nameAr: e.target.value })} placeholder="الاسم بالعربي" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={selectedStock.nameEn || ''} onChange={(e) => setSelectedStock({ ...selectedStock, nameEn: e.target.value })} placeholder="الاسم بالإنجليزي" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={marketPatch.closingPrice} onChange={(e) => setMarketPatch({ ...marketPatch, closingPrice: e.target.value })} placeholder="سعر الإغلاق" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={marketPatch.fairValue} onChange={(e) => setMarketPatch({ ...marketPatch, fairValue: e.target.value })} placeholder="القيمة العادلة" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <input value={marketPatch.peRatio} onChange={(e) => setMarketPatch({ ...marketPatch, peRatio: e.target.value })} placeholder="P/E Ratio" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                  <button type="submit" className="sm:col-span-2 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer">
                    <Save className="w-4 h-4" />
                    <span>حفظ كل تعديلات السهم</span>
                  </button>
                </form>
              )}
            </div>

            {/* Bulk Growth & PEG Importer */}
            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <h2 className="text-lg font-extrabold mb-2">استيراد بيانات النمو و PEG Ratio دفعة واحدة</h2>
              <textarea
                rows={4}
                value={bulkPegJson}
                onChange={(e) => setBulkPegJson(e.target.value)}
                className="num-ltr w-full p-3 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] mb-3"
              />
              <div className="flex flex-wrap gap-2.5">
                <button type="button" onClick={importGrowthPeg} className="px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold inline-flex items-center gap-1.5 cursor-pointer">
                  <Upload className="w-4 h-4" />
                  <span>استيراد وحساب PEG تلقائياً</span>
                </button>
                <button type="button" onClick={syncGrowthPegFromSws} className="px-5 py-2.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] font-bold inline-flex items-center gap-1.5 cursor-pointer hover:border-[var(--accent)]">
                  <RefreshCw className="w-4 h-4 text-[var(--accent)]" />
                  <span>مزامنة تلقائية من Simply Wall St</span>
                </button>
              </div>
            </div>
          </div>
        )}

        {tab === 'funds' && (
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <h1 className="text-xl font-extrabold mb-4">إدارة الصناديق الاستثمارية</h1>
            <div className="flex gap-2 mb-4">
              <input value={fundQ} onChange={(e) => setFundQ(e.target.value)} placeholder="ابحث عن صندوق..." className="flex-1 px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <button type="button" onClick={searchFunds} className="px-5 py-2.5 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">بحث</button>
            </div>
            {fundResults.length > 0 && (
              <div className="flex flex-wrap gap-2 mb-4">
                {fundResults.map((f) => (
                  <button key={f.id} type="button" onClick={() => setSelectedFund(f)} className="px-3 py-1.5 rounded-xl border border-[var(--border)] bg-[var(--bg)] text-[12.5px] font-bold cursor-pointer">
                    {f.nameAr}
                  </button>
                ))}
              </div>
            )}
            {selectedFund && (
              <form onSubmit={saveFund} className="flex flex-col gap-3 pt-4 border-t border-[var(--border)]">
                <input value={selectedFund.nameAr} onChange={(e) => setSelectedFund({ ...selectedFund, nameAr: e.target.value })} className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                <textarea rows={3} value={selectedFund.descriptionAr || ''} onChange={(e) => setSelectedFund({ ...selectedFund, descriptionAr: e.target.value })} placeholder="الوصف" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                <label className="flex items-center gap-2 text-[13.5px] font-bold">
                  <input type="checkbox" checked={Boolean(selectedFund.isIslamic)} onChange={(e) => setSelectedFund({ ...selectedFund, isIslamic: e.target.checked })} />
                  <span>متوافق شرعياً</span>
                </label>
                <button type="submit" className="py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">حفظ تعديلات الصندوق</button>
              </form>
            )}
          </div>
        )}

        {tab === 'ops' && (
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <h1 className="text-xl font-extrabold mb-4">عمليات السحب والتحديث الآلي</h1>
            <div className="flex flex-wrap gap-3">
              <button type="button" onClick={() => runOp('/api/scraping/run', 'سحب بيانات السوق')} className="px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold inline-flex items-center gap-2 cursor-pointer">
                <RefreshCw className="w-4 h-4" /><span>تشغيل سحب الأسهم</span>
              </button>
              <button type="button" onClick={() => runOp('/api/admin/funds/sync/run', 'مزامنة الصناديق')} className="px-5 py-2.5 rounded-full border border-[var(--border-strong)] font-bold cursor-pointer">
                مزامنة الصناديق
              </button>
              <button type="button" onClick={() => runOp('/api/market-snapshots/refresh', 'تحديث المؤشرات')} className="px-5 py-2.5 rounded-full border border-[var(--border-strong)] font-bold cursor-pointer">
                تحديث المؤشرات
              </button>
              <button type="button" onClick={() => runOp('/api/shariah/recompute-verdicts', 'إعادة حساب الأحكام الشرعية')} className="px-5 py-2.5 rounded-full border border-[var(--border-strong)] font-bold cursor-pointer">
                إعادة حساب الأحكام الشرعية
              </button>
            </div>
          </div>
        )}

        {tab === 'learn' && (
          <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <h1 className="text-xl font-extrabold mb-4">إدارة دروس الأكاديمية</h1>
            <form onSubmit={createLesson} className="grid grid-cols-1 sm:grid-cols-2 gap-3 mb-6">
              <input required value={newLesson.slug} onChange={(e) => setNewLesson({ ...newLesson, slug: e.target.value })} placeholder="slug (مثال: cash-flow-lesson)" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <input required value={newLesson.titleAr} onChange={(e) => setNewLesson({ ...newLesson, titleAr: e.target.value })} placeholder="عنوان الدرس" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <input required value={newLesson.summaryAr} onChange={(e) => setNewLesson({ ...newLesson, summaryAr: e.target.value })} placeholder="ملخص الدرس" className="sm:col-span-2 px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <textarea required rows={3} value={newLesson.contentMarkdown} onChange={(e) => setNewLesson({ ...newLesson, contentMarkdown: e.target.value })} placeholder="نقاط الدرس (سطر لكل نقطة)" className="sm:col-span-2 px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
              <button type="submit" className="sm:col-span-2 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">إضافة درس جديد</button>
            </form>
            <div className="flex flex-col gap-2">
              {learnRows.map((l) => (
                <div key={l.id} className="p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex justify-between">
                  <strong>{l.titleAr}</strong>
                  <span className="num-ltr text-[12px] text-[var(--ink-muted)]">{l.slug}</span>
                </div>
              ))}
            </div>
          </div>
        )}

        {tab === 'settings' && (
          <div className="flex flex-col gap-6">
            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <h1 className="text-xl font-extrabold mb-1">العائد الخالي من المخاطر (أذون الخزانة — محسن المحفظة)</h1>
              <p className="text-[13px] text-[var(--ink-muted)] mb-4">
                يُقرأ تلقائياً في أداة تكوين المحفظة (SIM / CCM) دون أن يدخله المستخدم.
              </p>
              <form onSubmit={saveRiskFreeRates} className="grid grid-cols-1 sm:grid-cols-3 gap-3 items-end">
                <div>
                  <label className="block text-[12px] font-bold mb-1">العائد الصافي بعد الضريبة (%)</label>
                  <input
                    required
                    type="number"
                    step="0.1"
                    value={rfNet}
                    onChange={(e) => setRfNet(e.target.value)}
                    className="num-ltr w-full px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                  />
                </div>
                <div>
                  <label className="block text-[12px] font-bold mb-1">العائد الإجمالي قبل الضريبة (%)</label>
                  <input
                    required
                    type="number"
                    step="0.1"
                    value={rfGross}
                    onChange={(e) => setRfGross(e.target.value)}
                    className="num-ltr w-full px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold"
                  />
                </div>
                <button type="submit" className="py-2.5 px-4 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
                  حفظ العائد المرجعي
                </button>
              </form>
            </div>

            <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
              <h2 className="text-lg font-extrabold mb-4">ثوابت المساعد الاقتصادي والنظام</h2>
              <form onSubmit={saveSetting} className="grid grid-cols-1 sm:grid-cols-3 gap-3 mb-6">
                <input required value={newSetting.key} onChange={(e) => setNewSetting({ ...newSetting, key: e.target.value })} placeholder="المفتاح (ASSISTANT_INFLATION_RATE)" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                <input required value={newSetting.value} onChange={(e) => setNewSetting({ ...newSetting, value: e.target.value })} placeholder="القيمة" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
                <button type="submit" className="py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">حفظ / تحديث</button>
              </form>
              <div className="flex flex-col gap-2">
                {settings.map((s) => (
                  <div key={s.key} className="p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex justify-between text-[13.5px]">
                    <strong className="num-ltr">{s.key}</strong>
                    <span className="num-ltr font-extrabold text-[var(--accent)]">{s.value}</span>
                  </div>
                ))}
              </div>
            </div>
          </div>
        )}
      </main>
    </div>
  );
}
