'use client';

import React from 'react';
import { RefreshCw, Save, Upload } from 'lucide-react';
import { SearchInput } from '@/components/MarketControls';
import type { StockSearchItem } from '@/components/admin/types';

export interface MarketPatchState {
  closingPrice: string;
  fairValue: string;
  peRatio: string;
  pbRatio: string;
  eps: string;
}

interface AdminStocksTabProps {
  stockQ: string;
  setStockQ: (value: string) => void;
  onSearchStocks: () => void;
  stockResults: StockSearchItem[];
  selectedStock: StockSearchItem | null;
  setSelectedStock: (stock: StockSearchItem | null) => void;
  marketPatch: MarketPatchState;
  setMarketPatch: (patch: MarketPatchState) => void;
  onSaveStockFull: (e: React.FormEvent) => void;
  busyOp: string | null;
  bulkPegJson: string;
  setBulkPegJson: (value: string) => void;
  onImportGrowthPeg: () => void;
  onSyncGrowthPegFromSws: () => void;
}

export function AdminStocksTab({
  stockQ,
  setStockQ,
  onSearchStocks,
  stockResults,
  selectedStock,
  setSelectedStock,
  marketPatch,
  setMarketPatch,
  onSaveStockFull,
  busyOp,
  bulkPegJson,
  setBulkPegJson,
  onImportGrowthPeg,
  onSyncGrowthPegFromSws,
}: AdminStocksTabProps) {
  return (
    <div className="flex flex-col gap-5">
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <h1 className="text-xl font-extrabold mb-4">البحث وتعديل أي سهم بالكامل</h1>
        <div className="flex flex-wrap gap-2 mb-4">
          <SearchInput
            value={stockQ}
            onChange={setStockQ}
            placeholder="ابحث برمز السهم أو اسمه (مثال: COMI)..."
            className="flex-1 min-w-[200px]"
          />
          <button
            type="button"
            onClick={onSearchStocks}
            className="px-5 py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] font-bold cursor-pointer"
          >
            بحث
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
                  selectedStock?.id === s.id
                    ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                    : 'border-[var(--border)] bg-[var(--bg)]'
                }`}
              >
                <span className="num-ltr">{s.ticker}</span> — {s.nameAr}
              </button>
            ))}
          </div>
        )}

        {selectedStock && (
          <form onSubmit={onSaveStockFull} className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-4 border-t border-[var(--border)]">
            <input value={selectedStock.ticker} onChange={(e) => setSelectedStock({ ...selectedStock, ticker: e.target.value })} placeholder="Ticker" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
            <input value={selectedStock.nameAr || ''} onChange={(e) => setSelectedStock({ ...selectedStock, nameAr: e.target.value })} placeholder="الاسم بالعربي" className="px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
            <input value={selectedStock.nameEn || ''} onChange={(e) => setSelectedStock({ ...selectedStock, nameEn: e.target.value })} placeholder="الاسم بالإنجليزي" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
            <input value={marketPatch.closingPrice} onChange={(e) => setMarketPatch({ ...marketPatch, closingPrice: e.target.value })} placeholder="سعر الإغلاق" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
            <input value={marketPatch.fairValue} onChange={(e) => setMarketPatch({ ...marketPatch, fairValue: e.target.value })} placeholder="القيمة العادلة" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
            <input value={marketPatch.peRatio} onChange={(e) => setMarketPatch({ ...marketPatch, peRatio: e.target.value })} placeholder="P/E Ratio" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
            <input value={marketPatch.pbRatio} onChange={(e) => setMarketPatch({ ...marketPatch, pbRatio: e.target.value })} placeholder="P/B Ratio" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
            <input value={marketPatch.eps} onChange={(e) => setMarketPatch({ ...marketPatch, eps: e.target.value })} placeholder="EPS (ربحية السهم)" className="num-ltr px-3 py-2 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]" />
            <button type="submit" disabled={busyOp === 'save-stock'} className="sm:col-span-2 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer">
              <Save className="w-4 h-4" />
              <span>حفظ كل تعديلات السهم</span>
            </button>
          </form>
        )}
      </div>

      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <h2 className="text-lg font-extrabold mb-2">استيراد بيانات النمو و PEG Ratio دفعة واحدة</h2>
        <textarea
          rows={4}
          value={bulkPegJson}
          onChange={(e) => setBulkPegJson(e.target.value)}
          className="num-ltr w-full p-3 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] mb-3"
        />
        <div className="flex flex-wrap gap-2.5">
          <button type="button" onClick={onImportGrowthPeg} className="px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold inline-flex items-center gap-1.5 cursor-pointer">
            <Upload className="w-4 h-4" />
            <span>استيراد وحساب PEG تلقائياً</span>
          </button>
          <button type="button" onClick={onSyncGrowthPegFromSws} className="px-5 py-2.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] font-bold inline-flex items-center gap-1.5 cursor-pointer hover:border-[var(--accent)]">
            <RefreshCw className="w-4 h-4 text-[var(--accent)]" />
            <span>مزامنة تلقائية من Simply Wall St</span>
          </button>
        </div>
      </div>
    </div>
  );
}
