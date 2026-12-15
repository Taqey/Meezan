'use client';

import React from 'react';
import { Save, Trash2 } from 'lucide-react';
import type { SystemSettingItem } from './types';

export function AdminSettingsPanel({
  inflationRate,
  setInflationRate,
  rfNet,
  setRfNet,
  rfGross,
  setRfGross,
  busyOp,
  onSaveEconomicConstants,
  newSetting,
  setNewSetting,
  onSaveNewSetting,
  settings,
  settingDrafts,
  setSettingDrafts,
  onUpsertSetting,
  onDeleteSetting,
}: {
  inflationRate: string;
  setInflationRate: (v: string) => void;
  rfNet: string;
  setRfNet: (v: string) => void;
  rfGross: string;
  setRfGross: (v: string) => void;
  busyOp: string | null;
  onSaveEconomicConstants: (e: React.FormEvent) => void;
  newSetting: { key: string; value: string; description: string };
  setNewSetting: (v: { key: string; value: string; description: string }) => void;
  onSaveNewSetting: (e: React.FormEvent) => void;
  settings: SystemSettingItem[];
  settingDrafts: Record<string, string>;
  setSettingDrafts: React.Dispatch<React.SetStateAction<Record<string, string>>>;
  onUpsertSetting: (key: string, value: string, description?: string | null) => void;
  onDeleteSetting: (key: string) => void;
}) {
  return (
    <div className="flex flex-col gap-5">
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <h1 className="text-xl font-extrabold mb-1">الثوابت الاقتصادية (المساعد الاقتصادي ومحسن المحفظة)</h1>
        <p className="text-[13px] text-[var(--ink-muted)] mb-4">
          التضخم يُستخدم تلقائياً في حاسبة الغلا والأهداف في المساعد الاقتصادي، والعائد الخالي من المخاطر في أداة تكوين المحفظة.
        </p>
        <form onSubmit={onSaveEconomicConstants} className="grid grid-cols-1 sm:grid-cols-4 gap-3 items-end">
          <div>
            <label className="block text-[12px] font-bold mb-1">معدل التضخم السنوي (%)</label>
            <input required type="number" step="0.1" value={inflationRate} onChange={(e) => setInflationRate(e.target.value)} className="num-ltr w-full px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
          </div>
          <div>
            <label className="block text-[12px] font-bold mb-1">العائد الصافي بعد الضريبة (%)</label>
            <input required type="number" step="0.1" value={rfNet} onChange={(e) => setRfNet(e.target.value)} className="num-ltr w-full px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
          </div>
          <div>
            <label className="block text-[12px] font-bold mb-1">العائد الإجمالي قبل الضريبة (%)</label>
            <input required type="number" step="0.1" value={rfGross} onChange={(e) => setRfGross(e.target.value)} className="num-ltr w-full px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] font-bold" />
          </div>
          <button type="submit" disabled={busyOp === 'save-econ'} className="py-2.5 px-4 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
            حفظ الثوابت
          </button>
        </form>
      </div>

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <h2 className="text-lg font-extrabold mb-4">كل إعدادات النظام (تعديل مباشر / إضافة / حذف)</h2>
        <form onSubmit={onSaveNewSetting} className="grid grid-cols-1 sm:grid-cols-4 gap-2.5 mb-5">
          <input required value={newSetting.key} onChange={(e) => setNewSetting({ ...newSetting, key: e.target.value })} placeholder="المفتاح (مثل: ASSISTANT_INFLATION_RATE)" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px]" />
          <input required value={newSetting.value} onChange={(e) => setNewSetting({ ...newSetting, value: e.target.value })} placeholder="القيمة" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px]" />
          <input value={newSetting.description} onChange={(e) => setNewSetting({ ...newSetting, description: e.target.value })} placeholder="وصف اختياري" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px]" />
          <button type="submit" className="py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">إضافة / حفظ</button>
        </form>

        <div className="flex flex-col gap-2">
          {settings.map((s) => (
            <div key={s.key} className="p-3 rounded-xl bg-[var(--bg)] border border-[var(--border)] flex flex-wrap items-center gap-2.5">
              <div className="min-w-[180px] flex-1">
                <strong className="num-ltr block text-[13px]">{s.key}</strong>
                {s.description && <small className="text-[11px] text-[var(--ink-muted)]">{s.description}</small>}
              </div>
              <input
                value={settingDrafts[s.key] ?? s.value}
                onChange={(e) => setSettingDrafts((prev) => ({ ...prev, [s.key]: e.target.value }))}
                className="num-ltr w-44 px-3 py-1.5 rounded-lg border border-[var(--border-strong)] bg-[var(--surface)] text-[13px] font-bold"
              />
              <button
                type="button"
                onClick={() => onUpsertSetting(s.key, settingDrafts[s.key] ?? s.value, s.description)}
                className="px-3 py-1.5 rounded-lg bg-[var(--accent)] text-[var(--accent-fg)] text-[12px] font-bold cursor-pointer inline-flex items-center gap-1"
              >
                <Save className="w-3.5 h-3.5" />
                <span>حفظ</span>
              </button>
              <button
                type="button"
                onClick={() => onDeleteSetting(s.key)}
                aria-label={`حذف ${s.key}`}
                className="p-1.5 rounded-lg text-[var(--bad)] hover:bg-[var(--bad-soft)] cursor-pointer"
              >
                <Trash2 className="w-4 h-4" />
              </button>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
