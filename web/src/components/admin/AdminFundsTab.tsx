'use client';

import React from 'react';
import { SearchInput } from '@/components/MarketControls';
import type { FundSearchItem } from '@/components/admin/types';

interface AdminFundsTabProps {
  fundQ: string;
  setFundQ: (value: string) => void;
  onSearchFunds: () => void;
  fundResults: FundSearchItem[];
  selectedFund: FundSearchItem | null;
  setSelectedFund: (fund: FundSearchItem | null) => void;
  onSaveFund: (e: React.FormEvent) => void;
  busyOp: string | null;
}

export function AdminFundsTab({
  fundQ,
  setFundQ,
  onSearchFunds,
  fundResults,
  selectedFund,
  setSelectedFund,
  onSaveFund,
  busyOp,
}: AdminFundsTabProps) {
  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
      <h1 className="text-xl font-extrabold mb-4">إدارة الصناديق الاستثمارية</h1>
      <div className="flex flex-wrap gap-2 mb-4">
        <SearchInput
          value={fundQ}
          onChange={setFundQ}
          placeholder="ابحث عن صندوق بالاسم..."
          className="flex-1 min-w-[200px]"
        />
        <button type="button" onClick={onSearchFunds} className="px-5 py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
          بحث
        </button>
      </div>
      {fundResults.length > 0 && (
        <div className="flex flex-wrap gap-2 mb-4">
          {fundResults.map((f) => (
            <button
              key={f.id}
              type="button"
              onClick={() => setSelectedFund(f)}
              className={`px-3 py-1.5 rounded-xl border text-[12.5px] font-bold cursor-pointer ${
                selectedFund?.id === f.id
                  ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                  : 'border-[var(--border)] bg-[var(--bg)]'
              }`}
            >
              {f.nameAr}
            </button>
          ))}
        </div>
      )}
      {selectedFund && (
        <form onSubmit={onSaveFund} className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-4 border-t border-[var(--border)]">
          <input value={selectedFund.nameAr} onChange={(e) => setSelectedFund({ ...selectedFund, nameAr: e.target.value })} placeholder="اسم الصندوق بالعربي" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
          <input value={selectedFund.nameEn || ''} onChange={(e) => setSelectedFund({ ...selectedFund, nameEn: e.target.value })} placeholder="اسم الصندوق بالإنجليزي" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
          <input
            type="number"
            step="0.01"
            value={selectedFund.managementFee ?? ''}
            onChange={(e) =>
              setSelectedFund({
                ...selectedFund,
                managementFee: e.target.value === '' ? null : Number(e.target.value),
              })
            }
            placeholder="المصاريف الإدارية (%)"
            className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]"
          />
          <div className="flex flex-wrap items-center gap-4 px-2">
            <label className="flex items-center gap-2 text-[13.5px] font-bold cursor-pointer">
              <input type="checkbox" checked={Boolean(selectedFund.isIslamic)} onChange={(e) => setSelectedFund({ ...selectedFund, isIslamic: e.target.checked })} />
              <span>متوافق شرعياً</span>
            </label>
            <label className="flex items-center gap-2 text-[13.5px] font-bold cursor-pointer">
              <input type="checkbox" checked={Boolean(selectedFund.isFeatured)} onChange={(e) => setSelectedFund({ ...selectedFund, isFeatured: e.target.checked })} />
              <span>صندوق مميز</span>
            </label>
          </div>
          <textarea rows={3} value={selectedFund.descriptionAr || ''} onChange={(e) => setSelectedFund({ ...selectedFund, descriptionAr: e.target.value })} placeholder="الوصف" className="sm:col-span-2 px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
          <button type="submit" disabled={busyOp === 'save-fund'} className="sm:col-span-2 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer">
            حفظ تعديلات الصندوق
          </button>
        </form>
      )}
    </div>
  );
}
