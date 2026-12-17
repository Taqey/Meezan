'use client';

import { Check, Search, Sparkles, Trash2, UploadCloud } from 'lucide-react';
import type { PriceSeries } from '@/lib/portfolio-optimizer';
import type { CatalogStock } from '@/lib/portfolio-data-loader';

interface OptimizerAssetPickerProps {
  mode: 'stocks' | 'sectors';
  catalog: CatalogStock[];
  filteredCatalog: CatalogStock[];
  selectedTickers: string[];
  activePoolCount: number;
  sectors: string[];
  activeSector: string;
  onSelectSector: (sec: string) => void;
  search: string;
  onSearchChange: (q: string) => void;
  loadingData: boolean;
  showCustomUpload: boolean;
  onToggleCustomUpload: () => void;
  customStocks: PriceSeries[];
  onToggleTicker: (ticker: string) => void;
  onApplyQuickPreset: () => void;
  onSelectAllFiltered: () => void;
  onClearSelection: () => void;
  onStocksUpload: (files: FileList | null) => void;
  onUpdateCustomSector: (name: string, sector: string) => void;
  onRemoveCustomStock: (name: string) => void;
}

export function OptimizerAssetPicker({
  mode,
  catalog,
  filteredCatalog,
  selectedTickers,
  activePoolCount,
  sectors,
  activeSector,
  onSelectSector,
  search,
  onSearchChange,
  loadingData,
  showCustomUpload,
  onToggleCustomUpload,
  customStocks,
  onToggleTicker,
  onApplyQuickPreset,
  onSelectAllFiltered,
  onClearSelection,
  onStocksUpload,
  onUpdateCustomSector,
  onRemoveCustomStock,
}: OptimizerAssetPickerProps) {
  return (
    <div className="mb-5">
      <div className="flex flex-wrap items-center justify-between gap-3 mb-3">
        <div>
          <strong className="text-[14.5px] block">
            اختر أسهم البورصة المصرية ({activePoolCount} محدد من {catalog.length} سهم متاح)
          </strong>
          <span className="text-[12px] text-[var(--ink-muted)]">
            بيانات يومية محملة تلقائياً من 2020/01/01 — لا حاجة لرفع ملفات
          </span>
        </div>

        <div className="flex flex-wrap gap-2">
          <button
            type="button"
            onClick={onApplyQuickPreset}
            className="inline-flex items-center gap-1 px-3 py-1.5 rounded-full bg-[var(--bg)] border border-[var(--border-strong)] text-[12px] font-bold cursor-pointer hover:border-[var(--accent)]"
          >
            <Sparkles className="w-3.5 h-3.5 text-[var(--gold)]" />
            <span>محفظة متنوعة سريعة</span>
          </button>
          <button
            type="button"
            onClick={onSelectAllFiltered}
            className="px-3 py-1.5 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px] font-bold cursor-pointer"
          >
            تحديد المعروض ({filteredCatalog.length})
          </button>
          <button
            type="button"
            onClick={onClearSelection}
            className="px-3 py-1.5 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px] font-bold text-[var(--bad)] cursor-pointer"
          >
            مسح التحديد
          </button>
        </div>
      </div>

      <div className="flex flex-col gap-2.5 mb-3">
        <div className="relative">
          <Search className="w-4 h-4 text-[var(--ink-muted)] absolute top-1/2 -translate-y-1/2 start-3.5 pointer-events-none" />
          <input
            type="text"
            value={search}
            onChange={(e) => onSearchChange(e.target.value)}
            placeholder="ابحث بكود السهم (مثل COMI) أو اسم الشركة..."
            className="w-full ps-10 pe-4 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[13.5px]"
          />
        </div>

        <div className="flex flex-wrap gap-1.5">
          {sectors.map((sec) => (
            <button
              key={sec}
              type="button"
              onClick={() => onSelectSector(sec)}
              className={`px-3 py-1 rounded-full text-[11.5px] font-bold border cursor-pointer ${
                activeSector === sec
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)] border-[var(--accent)]'
                  : 'bg-[var(--bg)] border-[var(--border)] text-[var(--ink-secondary)]'
              }`}
            >
              {sec}
            </button>
          ))}
        </div>
      </div>

      {loadingData ? (
        <div className="p-6 rounded-2xl bg-[var(--bg)] border border-[var(--border)] text-center text-[13px] text-[var(--ink-muted)]">
          جارٍ تحميل قاعدة بيانات الأسهم التاريخية (2020 → اليوم)...
        </div>
      ) : (
        <div className="max-h-72 overflow-y-auto p-3 rounded-2xl bg-[var(--bg)] border border-[var(--border)] grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-2">
          {filteredCatalog.map((s) => {
            const selected = selectedTickers.includes(s.ticker);
            return (
              <button
                key={s.ticker}
                type="button"
                onClick={() => onToggleTicker(s.ticker)}
                className={`flex items-center justify-between gap-2 px-3 py-2 rounded-xl border text-start cursor-pointer transition-colors ${
                  selected
                    ? 'bg-[var(--surface)] border-[var(--accent)]'
                    : 'bg-transparent border-[var(--border)] hover:border-[var(--border-strong)]'
                }`}
              >
                <div className="min-w-0">
                  <div className="flex items-center gap-1.5">
                    <strong className="num-ltr text-[12.5px]">{s.ticker}</strong>
                    <span className="text-[10.5px] px-1.5 py-0.5 rounded bg-[var(--surface-subtle)] text-[var(--ink-muted)]">
                      {s.sector}
                    </span>
                  </div>
                  <span className="block text-[11.5px] text-[var(--ink-secondary)] truncate">
                    {s.nameAr}
                  </span>
                </div>
                <span
                  className={`w-5 h-5 rounded-md shrink-0 flex items-center justify-center border ${
                    selected
                      ? 'bg-[var(--accent)] border-[var(--accent)] text-[var(--accent-fg)]'
                      : 'border-[var(--border-strong)]'
                  }`}
                >
                  {selected && <Check className="w-3.5 h-3.5" />}
                </span>
              </button>
            );
          })}
        </div>
      )}

      <div className="mt-3">
        <button
          type="button"
          onClick={onToggleCustomUpload}
          className="inline-flex items-center gap-1.5 text-[12px] font-bold text-[var(--accent)] cursor-pointer"
        >
          <UploadCloud className="w-3.5 h-3.5" />
          <span>{showCustomUpload ? 'إخفاء رفع الملفات الإضافية' : 'رفع ملفات CSV / Excel إضافية (اختياري)'}</span>
        </button>

        {showCustomUpload && (
          <div className="mt-2 p-4 rounded-2xl border border-dashed border-[var(--border-strong)] bg-[var(--bg)] flex flex-col gap-3">
            <label className="flex items-center justify-center gap-2 text-[13px] font-bold cursor-pointer text-[var(--ink-secondary)]">
              <UploadCloud className="w-4 h-4 text-[var(--accent)]" />
              <span>اختر ملفات أسهم إضافية (CSV / XLSX)</span>
              <input type="file" multiple accept=".csv,.xlsx" onChange={(e) => onStocksUpload(e.target.files)} className="sr-only" />
            </label>

            {customStocks.length > 0 && (
              <div className="flex flex-wrap gap-2">
                {customStocks.map((s) => (
                  <div key={s.name} className="inline-flex items-center gap-2 px-3 py-1 rounded-xl bg-[var(--surface)] border border-[var(--border)] text-[12px]">
                    <strong className="num-ltr">{s.name}</strong>
                    <span className="text-[var(--ink-muted)] num-ltr">({s.points.length})</span>
                    {mode === 'sectors' && (
                      <input
                        value={s.sector || ''}
                        onChange={(e) => onUpdateCustomSector(s.name, e.target.value)}
                        placeholder="القطاع"
                        className="w-20 px-1.5 py-0.5 rounded border border-[var(--border)] bg-[var(--bg)] text-[11.5px]"
                      />
                    )}
                    <button type="button" onClick={() => onRemoveCustomStock(s.name)} className="text-[var(--bad)] cursor-pointer" aria-label="إزالة">
                      <Trash2 className="w-3.5 h-3.5" />
                    </button>
                  </div>
                ))}
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
}
