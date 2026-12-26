'use client';

import React, { useCallback, useEffect, useState } from 'react';
import { Check, Coins, RefreshCw, Save, SlidersHorizontal } from 'lucide-react';
import { formatApiError } from '@meezan/core/api/formatApiError';
import { Num } from '@/components/ui/Num';
import { Spinner } from '@/components/ui/Spinner';
import { adminReferenceApi } from '../api/adminReferenceApi';
import type {
  AdminAssumptionDto,
  AdminGoldDto,
  AdminPermission,
} from '../api/adminTypes';

export interface AdminReferenceViewProps {
  isDemoPreview: boolean;
  hasPermission: (perm: AdminPermission) => boolean;
}

const ASSUMPTION_LABELS: Record<string, string> = {
  inflation: 'التضخم السنوي (%)',
  'riskFree.net': 'العائد الآمن بعد الضريبة (%)',
  'bill.364': 'أذون الخزانة 364 يوم (%)',
  'bill.273': 'أذون الخزانة 273 يوم (%)',
  'bill.182': 'أذون الخزانة 182 يوم (%)',
  'bill.91': 'أذون الخزانة 91 يوم (%)',
  'fx.usd': 'سعر صرف الدولار (جنيه)',
  'certificate.1y': 'شهادة بنكية سنوية (%)',
  'certificate.3y': 'شهادة بنكية 3 سنوات (%)',
  'fixedIncome.net': 'دخل ثابت صافي (%)',
  debtMargin: 'هامش فايدة الدين المرتفع (%)',
  highDebtRate: 'حد الدين المرتفع (%)',
  splitDebtRate: 'حد تقسيم الدين والاستثمار (%)',
};

interface DraftAssumption {
  value: string;
  asOf: string;
  source: string;
}

export function AdminReferenceView({
  isDemoPreview,
  hasPermission,
}: AdminReferenceViewProps) {
  const canWrite = hasPermission('market.write');

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);
  const [assumptions, setAssumptions] = useState<AdminAssumptionDto[]>([]);
  const [drafts, setDrafts] = useState<Record<string, DraftAssumption>>({});
  const [savingKey, setSavingKey] = useState<string | null>(null);
  const [savedKey, setSavedKey] = useState<string | null>(null);

  // Gold 21k manual form
  const [goldList, setGoldList] = useState<AdminGoldDto[]>([]);
  const [goldSell, setGoldSell] = useState('');
  const [goldBuy, setGoldBuy] = useState('');
  const [goldDate, setGoldDate] = useState(() => new Date().toISOString().slice(0, 10));
  const [goldSource, setGoldSource] = useState('إدخال يدوي من الإدارة');
  const [savingGold, setSavingGold] = useState(false);

  const loadReference = useCallback(async () => {
    setLoading(true);
    setError(null);
    if (isDemoPreview) {
      const demoAssumptions: AdminAssumptionDto[] = [
        { key: 'inflation', value: 23.5, asOf: '2026-12-01', updatedAt: new Date().toISOString(), source: 'CBE', updatedBy: 'admin' },
        { key: 'riskFree.net', value: 21.2, asOf: '2026-12-01', updatedAt: new Date().toISOString(), source: 'CBE', updatedBy: 'admin' },
        { key: 'bill.364', value: 26.5, asOf: '2026-12-01', updatedAt: new Date().toISOString(), source: 'CBE', updatedBy: 'admin' },
        { key: 'fx.usd', value: 50.85, asOf: '2026-12-24', updatedAt: new Date().toISOString(), source: 'CBE', updatedBy: 'admin' },
      ];
      const demoGold: AdminGoldDto[] = [
        { karat: 21, pricePerGram: 3820, buyPerGram: 3795, pricedOn: '2026-12-24', source: 'السوق المحلي', updatedAt: new Date().toISOString(), pricedAt: new Date().toISOString() },
      ];
      setAssumptions(demoAssumptions);
      setGoldList(demoGold);
      const nextDrafts: Record<string, DraftAssumption> = {};
      for (const a of demoAssumptions) {
        nextDrafts[a.key] = { value: String(a.value), asOf: a.asOf, source: a.source ?? '' };
      }
      setDrafts(nextDrafts);
      setGoldSell('3820');
      setGoldBuy('3795');
      setGoldDate('2026-12-24');
      setGoldSource('السوق المحلي');
      setLoading(false);
      return;
    }

    try {
      const data = await adminReferenceApi.getReference();
      setAssumptions(data.assumptions);
      setGoldList(data.gold);
      const nextDrafts: Record<string, DraftAssumption> = {};
      for (const a of data.assumptions) {
        nextDrafts[a.key] = {
          value: String(a.value),
          asOf: a.asOf,
          source: a.source ?? '',
        };
      }
      setDrafts(nextDrafts);
      const g21 = data.gold.find((g) => g.karat === 21);
      if (g21) {
        setGoldSell(String(g21.pricePerGram));
        setGoldBuy(g21.buyPerGram !== null ? String(g21.buyPerGram) : '');
        setGoldDate(g21.pricedOn);
        setGoldSource(g21.source);
      }
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحميل ثوابت السوق والذهب.', true));
    } finally {
      setLoading(false);
    }
  }, [isDemoPreview]);

  useEffect(() => {
    void loadReference();
  }, [loadReference]);

  async function handleSaveAssumption(key: string) {
    if (!canWrite || isDemoPreview) return;
    const draft = drafts[key];
    if (!draft) return;
    const numericVal = Number(draft.value);
    if (!Number.isFinite(numericVal)) {
      setError(`القيمة المدخلة لـ ${key} غير صالحة.`);
      return;
    }

    setSavingKey(key);
    setError(null);
    setNotice(null);
    try {
      await adminReferenceApi.updateAssumption(key, {
        value: numericVal,
        asOf: draft.asOf,
        source: draft.source.trim() || 'Admin',
      });
      setSavedKey(key);
      setNotice(`تم حفظ الثابت (${key}) بقيمة ${numericVal} بنجاح.`);
      setTimeout(() => setSavedKey((cur) => (cur === key ? null : cur)), 2500);
      await loadReference();
    } catch (err) {
      setError(formatApiError(err, `تعذّر حفظ الثابت ${key}.`, true));
    } finally {
      setSavingKey(null);
    }
  }

  async function handleSaveGold(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    if (!canWrite || isDemoPreview) return;
    const sellNum = Number(goldSell);
    const buyNum = goldBuy.trim() ? Number(goldBuy) : null;
    if (!Number.isFinite(sellNum) || sellNum <= 0) {
      setError('أدخل سعر بيع صالح لجرام الذهب عيار 21.');
      return;
    }

    setSavingGold(true);
    setError(null);
    setNotice(null);
    try {
      await adminReferenceApi.updateGold(21, {
        pricePerGram: sellNum,
        buyPerGram: buyNum,
        pricedOn: goldDate,
        source: goldSource.trim() || 'Admin',
      });
      setNotice(`تم تحديث سعر جرام الذهب عيار 21 إلى ${sellNum} جنيه بنجاح.`);
      await loadReference();
    } catch (err) {
      setError(formatApiError(err, 'تعذّر تحديث سعر الذهب.', true));
    } finally {
      setSavingGold(false);
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div>
          <h1 className="text-xl sm:text-2xl font-bold text-[#06150F]">
            ثوابت السوق والذهب
          </h1>
          <p className="text-sm text-slate-600 mt-0.5">
            تحديث ثوابت أدوات القرار (التضخم، العائد الآمن، أذون الخزانة، الدولار) وسعر الذهب عيار 21
          </p>
        </div>
        <button
          type="button"
          onClick={() => void loadReference()}
          className="min-h-[42px] inline-flex items-center gap-2 rounded-xl border border-slate-300 bg-white px-4 text-sm font-semibold text-slate-800 hover:bg-slate-50 cursor-pointer"
        >
          <RefreshCw className={`h-4 w-4 ${loading ? 'animate-spin' : ''}`} />
          تحديث
        </button>
      </div>

      {error ? (
        <div role="alert" className="rounded-2xl border border-[#FF5B47]/30 bg-[#FF5B47]/10 p-4 text-sm text-[#9A1B0E]">
          {error}
        </div>
      ) : null}

      {notice ? (
        <div role="status" className="rounded-2xl border border-emerald-300 bg-emerald-50 p-4 text-sm text-emerald-900">
          {notice}
        </div>
      ) : null}

      {loading ? (
        <div className="flex justify-center py-12">
          <Spinner size={28} />
        </div>
      ) : (
        <div className="space-y-6">
          {/* Gold 21k Manual Editor */}
          <section className="rounded-2xl bg-white border border-slate-200 p-5 space-y-4">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <Coins className="h-5 w-5 text-amber-600" />
                <h2 className="text-base font-bold text-[#06150F]">
                  سعر الذهب عيار 21 (يدوي)
                </h2>
              </div>
              {goldList[0] ? (
                <span className="text-xs text-slate-500">
                  آخر تحديث: <Num>{goldList[0].pricedOn}</Num>
                </span>
              ) : null}
            </div>

            <form
              onSubmit={handleSaveGold}
              className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-3 items-end"
            >
              <div>
                <label htmlFor="gold-sell" className="block text-xs font-semibold text-slate-600 mb-1">
                  سعر البيع (جنيه/جرام)
                </label>
                <input
                  id="gold-sell"
                  type="number"
                  step="0.01"
                  dir="ltr"
                  disabled={!canWrite || isDemoPreview}
                  value={goldSell}
                  onChange={(e) => setGoldSell(e.target.value)}
                  className="w-full min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
                />
              </div>

              <div>
                <label htmlFor="gold-buy" className="block text-xs font-semibold text-slate-600 mb-1">
                  سعر الشراء (اختياري)
                </label>
                <input
                  id="gold-buy"
                  type="number"
                  step="0.01"
                  dir="ltr"
                  disabled={!canWrite || isDemoPreview}
                  value={goldBuy}
                  onChange={(e) => setGoldBuy(e.target.value)}
                  className="w-full min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
                />
              </div>

              <div>
                <label htmlFor="gold-date" className="block text-xs font-semibold text-slate-600 mb-1">
                  تاريخ التسعير
                </label>
                <input
                  id="gold-date"
                  type="date"
                  disabled={!canWrite || isDemoPreview}
                  value={goldDate}
                  onChange={(e) => setGoldDate(e.target.value)}
                  className="w-full min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
                />
              </div>

              <div>
                <label htmlFor="gold-source" className="block text-xs font-semibold text-slate-600 mb-1">
                  المصدر
                </label>
                <input
                  id="gold-source"
                  type="text"
                  disabled={!canWrite || isDemoPreview}
                  value={goldSource}
                  onChange={(e) => setGoldSource(e.target.value)}
                  className="w-full min-h-[42px] rounded-xl border border-slate-300 px-3 text-sm"
                />
              </div>

              {canWrite ? (
                <button
                  type="submit"
                  disabled={savingGold || isDemoPreview}
                  className="min-h-[42px] inline-flex items-center justify-center gap-2 rounded-xl bg-[#10B981] hover:bg-[#059669] disabled:opacity-50 text-[#06150F] text-sm font-bold cursor-pointer"
                >
                  <Save className="h-4 w-4" />
                  <span>{savingGold ? 'جاري الحفظ...' : 'حفظ السعر'}</span>
                </button>
              ) : null}
            </form>
          </section>

          {/* Assumptions Table */}
          <section className="rounded-2xl bg-white border border-slate-200 overflow-hidden">
            <div className="flex items-center gap-2 px-5 py-4 border-b border-slate-200">
              <SlidersHorizontal className="h-4 w-4 text-[#06281E]" />
              <h2 className="text-base font-bold text-[#06150F]">
                ثوابت أدوات القرار والمساعد الاقتصادي
              </h2>
            </div>

            <div className="divide-y divide-slate-100">
              {assumptions.map((item) => {
                const draft = drafts[item.key] ?? {
                  value: String(item.value),
                  asOf: item.asOf,
                  source: item.source ?? '',
                };
                const isSaving = savingKey === item.key;
                const isSaved = savedKey === item.key;

                return (
                  <div
                    key={item.key}
                    className="p-4 grid grid-cols-1 lg:grid-cols-12 gap-3 items-center"
                  >
                    <div className="lg:col-span-4">
                      <div className="font-bold text-sm text-[#06150F]">
                        {ASSUMPTION_LABELS[item.key] ?? item.key}
                      </div>
                      <div className="text-xs font-mono text-slate-500" dir="ltr">
                        {item.key}
                      </div>
                    </div>

                    <div className="lg:col-span-2">
                      <input
                        type="number"
                        step="0.01"
                        dir="ltr"
                        aria-label={`قيمة ${item.key}`}
                        disabled={!canWrite || isDemoPreview}
                        value={draft.value}
                        onChange={(e) =>
                          setDrafts((prev) => ({
                            ...prev,
                            [item.key]: { ...draft, value: e.target.value },
                          }))
                        }
                        className="w-full min-h-[40px] rounded-xl border border-slate-300 px-3 text-sm font-mono"
                      />
                    </div>

                    <div className="lg:col-span-2">
                      <input
                        type="date"
                        aria-label={`تاريخ ${item.key}`}
                        disabled={!canWrite || isDemoPreview}
                        value={draft.asOf}
                        onChange={(e) =>
                          setDrafts((prev) => ({
                            ...prev,
                            [item.key]: { ...draft, asOf: e.target.value },
                          }))
                        }
                        className="w-full min-h-[40px] rounded-xl border border-slate-300 px-3 text-xs"
                      />
                    </div>

                    <div className="lg:col-span-2">
                      <input
                        type="text"
                        dir="ltr"
                        aria-label={`مصدر ${item.key}`}
                        disabled={!canWrite || isDemoPreview}
                        value={draft.source}
                        onChange={(e) =>
                          setDrafts((prev) => ({
                            ...prev,
                            [item.key]: { ...draft, source: e.target.value },
                          }))
                        }
                        placeholder="المصدر"
                        className="w-full min-h-[40px] rounded-xl border border-slate-300 px-3 text-xs text-left font-mono"
                      />
                    </div>

                    <div className="lg:col-span-2 flex justify-end">
                      {canWrite ? (
                        <button
                          type="button"
                          disabled={isSaving || isDemoPreview}
                          onClick={() => void handleSaveAssumption(item.key)}
                          className={`min-h-[40px] w-full sm:w-auto px-4 inline-flex items-center justify-center gap-1.5 rounded-xl text-xs font-bold transition-colors cursor-pointer disabled:opacity-50 ${
                            isSaved
                              ? 'bg-emerald-600 text-white'
                              : 'bg-[#06281E] hover:bg-[#0B3D2E] text-white'
                          }`}
                        >
                          {isSaved ? (
                            <>
                              <Check className="h-3.5 w-3.5" /> تم الحفظ
                            </>
                          ) : (
                            <>
                              <Save className="h-3.5 w-3.5" />
                              {isSaving ? 'حفظ...' : 'حفظ'}
                            </>
                          )}
                        </button>
                      ) : (
                        <span className="text-xs text-slate-400">للقراءة فقط</span>
                      )}
                    </div>
                  </div>
                );
              })}
            </div>
          </section>
        </div>
      )}
    </div>
  );
}
