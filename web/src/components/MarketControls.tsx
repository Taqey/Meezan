'use client';

import React, { useCallback, useEffect, useLayoutEffect, useMemo, useRef, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import {
  BarChart3,
  Check,
  ChevronDown,
  Layers,
  Plus,
  Search,
  ShieldCheck,
  SlidersHorizontal,
  X,
} from 'lucide-react';
import { SortDirectionArrow } from './AnimatedIcons';
import type { SortDir, StockFilterState } from '@/lib/stock-valuation';

export interface SortOption<T extends string = string> {
  value: T;
  label: string;
}

interface SortMenuProps<T extends string = string> {
  field: T;
  dir: SortDir;
  options: ReadonlyArray<SortOption<T>>;
  onChangeField: (field: T) => void;
  onToggleDir: () => void;
  label?: string;
}

/** Shared, viewport-clamped animated sort selector with 180-degree direction arrow. */
export function SortMenu<T extends string = string>({
  field,
  dir,
  options,
  onChangeField,
  onToggleDir,
  label = 'ترتيب:',
}: SortMenuProps<T>) {
  const [open, setOpen] = useState(false);
  const [sortArrowHovered, setSortArrowHovered] = useState(false);
  const rootRef = useRef<HTMLDivElement>(null);
  const triggerRef = useRef<HTMLDivElement>(null);
  const [menuPos, setMenuPos] = useState<{ top: number; left: number; width: number } | null>(null);

  const updateMenuPosition = useCallback(() => {
    const el = triggerRef.current;
    if (!el) return;
    const margin = 12;
    const vw = window.innerWidth;
    const vh = window.innerHeight;
    const rect = el.getBoundingClientRect();
    const width = Math.min(210, vw - margin * 2);
    const left = Math.max(margin, Math.min(rect.right - width, vw - width - margin));
    const top = Math.max(margin, Math.min(rect.bottom + 8, vh - 220));
    setMenuPos({ top, left, width });
  }, []);

  useLayoutEffect(() => {
    if (!open) return;
    updateMenuPosition();
  }, [open, updateMenuPosition]);

  useEffect(() => {
    if (!open) return;
    const onPointerDown = (e: MouseEvent) => {
      if (rootRef.current && !rootRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setOpen(false);
    };
    document.addEventListener('mousedown', onPointerDown);
    document.addEventListener('keydown', onKeyDown);
    window.addEventListener('resize', updateMenuPosition);
    window.addEventListener('scroll', updateMenuPosition, { passive: true });
    return () => {
      document.removeEventListener('mousedown', onPointerDown);
      document.removeEventListener('keydown', onKeyDown);
      window.removeEventListener('resize', updateMenuPosition);
      window.removeEventListener('scroll', updateMenuPosition);
    };
  }, [open, updateMenuPosition]);

  const currentLabel = options.find((o) => o.value === field)?.label ?? options[0]?.label ?? '';

  return (
    <div ref={rootRef} className="relative inline-flex items-center">
      <div
        ref={triggerRef}
        className="h-[40px] inline-flex items-center gap-1 px-2.5 rounded-xl border border-[var(--border)] bg-[var(--surface)] text-[12.5px] whitespace-nowrap hover:border-[var(--border-strong)] transition-colors"
      >
        <button
          type="button"
          aria-haspopup="listbox"
          aria-expanded={open}
          onClick={() => setOpen((v) => !v)}
          className="inline-flex items-center gap-1.5 px-1 py-0.5 font-bold text-[var(--ink)] cursor-pointer bg-transparent border-0"
        >
          <span className="text-[var(--ink-muted)]">{label}</span>
          <span>{currentLabel}</span>
          <motion.span
            animate={{ rotate: open ? 180 : 0 }}
            transition={{ duration: 0.16, ease: [0.16, 1, 0.3, 1] }}
            className="inline-flex text-[var(--ink-muted)]"
          >
            <ChevronDown className="w-3.5 h-3.5" />
          </motion.span>
        </button>

        <span className="w-px h-4 bg-[var(--border)] mx-0.5" />

        <button
          type="button"
          onClick={onToggleDir}
          onMouseEnter={() => setSortArrowHovered(true)}
          onMouseLeave={() => setSortArrowHovered(false)}
          className="p-1 rounded-lg hover:bg-[var(--surface-subtle)] active:scale-90 cursor-pointer text-[var(--accent)] transition-all bg-transparent border-0"
          title={dir === 'desc' ? 'تنازلي' : 'تصاعدي'}
          aria-label={dir === 'desc' ? 'ترتيب تنازلي' : 'ترتيب تصاعدي'}
        >
          <SortDirectionArrow dir={dir} hovered={sortArrowHovered} className="w-3.5 h-3.5" />
        </button>
      </div>

      <AnimatePresence>
        {open && menuPos && (
          <motion.div
            initial={{ opacity: 0, y: -6, scale: 0.98 }}
            animate={{ opacity: 1, y: 0, scale: 1 }}
            exit={{ opacity: 0, y: -4, scale: 0.98 }}
            transition={{ duration: 0.15, ease: [0.16, 1, 0.3, 1] }}
            style={{ top: menuPos.top, left: menuPos.left, width: menuPos.width }}
            className="fixed z-50 rounded-2xl bg-[var(--surface)] border border-[var(--border-strong)] shadow-2xl p-1.5 max-h-[320px] overflow-y-auto"
          >
            {options.map((opt) => {
              const active = opt.value === field;
              return (
                <button
                  key={opt.value}
                  type="button"
                  onClick={() => {
                    onChangeField(opt.value);
                    setOpen(false);
                  }}
                  className={`w-full flex items-center justify-between gap-2 px-3 py-2 rounded-xl text-[12.5px] font-bold cursor-pointer transition-colors border-0 text-start ${
                    active
                      ? 'bg-[var(--accent-soft)] text-[var(--accent)]'
                      : 'bg-transparent text-[var(--ink)] hover:bg-[var(--surface-subtle)]'
                  }`}
                >
                  <span>{opt.label}</span>
                  {active && <Check className="w-4 h-4 shrink-0" />}
                </button>
              );
            })}
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}

interface StyledSelectProps<T extends string = string> {
  value: T;
  options: ReadonlyArray<SortOption<T>>;
  onChange: (value: T) => void;
  ariaLabel?: string;
  className?: string;
}

/** Shared, viewport-clamped animated selection box replacing native <select>. */
export function StyledSelect<T extends string = string>({
  value,
  options,
  onChange,
  ariaLabel,
  className = '',
}: StyledSelectProps<T>) {
  const [open, setOpen] = useState(false);
  const rootRef = useRef<HTMLDivElement>(null);
  const triggerRef = useRef<HTMLButtonElement>(null);
  const [menuPos, setMenuPos] = useState<{ top: number; left: number; width: number } | null>(null);

  const updateMenuPosition = useCallback(() => {
    const el = triggerRef.current;
    if (!el) return;
    const margin = 12;
    const vw = window.innerWidth;
    const vh = window.innerHeight;
    const rect = el.getBoundingClientRect();
    const width = Math.min(Math.max(rect.width, 200), vw - margin * 2);
    const left = Math.max(margin, Math.min(rect.right - width, vw - width - margin));
    const top = Math.max(margin, Math.min(rect.bottom + 8, vh - 220));
    setMenuPos({ top, left, width });
  }, []);

  useLayoutEffect(() => {
    if (!open) return;
    updateMenuPosition();
  }, [open, updateMenuPosition]);

  useEffect(() => {
    if (!open) return;
    const onPointerDown = (e: MouseEvent) => {
      if (rootRef.current && !rootRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setOpen(false);
    };
    document.addEventListener('mousedown', onPointerDown);
    document.addEventListener('keydown', onKeyDown);
    window.addEventListener('resize', updateMenuPosition);
    window.addEventListener('scroll', updateMenuPosition, { passive: true });
    return () => {
      document.removeEventListener('mousedown', onPointerDown);
      document.removeEventListener('keydown', onKeyDown);
      window.removeEventListener('resize', updateMenuPosition);
      window.removeEventListener('scroll', updateMenuPosition);
    };
  }, [open, updateMenuPosition]);

  const currentLabel = options.find((o) => o.value === value)?.label ?? options[0]?.label ?? '';

  return (
    <div ref={rootRef} className={`relative ${className}`}>
      <button
        ref={triggerRef}
        type="button"
        aria-label={ariaLabel}
        aria-haspopup="listbox"
        aria-expanded={open}
        onClick={() => setOpen((v) => !v)}
        className="w-full flex items-center justify-between gap-2 px-3 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[14px] font-bold text-[var(--ink)] cursor-pointer hover:border-[var(--accent)] transition-colors text-start"
      >
        <span className="truncate">{currentLabel}</span>
        <motion.span
          animate={{ rotate: open ? 180 : 0 }}
          transition={{ duration: 0.16, ease: [0.16, 1, 0.3, 1] }}
          className="inline-flex text-[var(--ink-muted)] shrink-0"
        >
          <ChevronDown className="w-4 h-4" />
        </motion.span>
      </button>

      <AnimatePresence>
        {open && menuPos && (
          <motion.div
            initial={{ opacity: 0, y: -6, scale: 0.98 }}
            animate={{ opacity: 1, y: 0, scale: 1 }}
            exit={{ opacity: 0, y: -4, scale: 0.98 }}
            transition={{ duration: 0.15, ease: [0.16, 1, 0.3, 1] }}
            style={{ top: menuPos.top, left: menuPos.left, width: menuPos.width }}
            className="fixed z-50 rounded-2xl bg-[var(--surface)] border border-[var(--border-strong)] shadow-2xl p-1.5 max-h-[280px] overflow-y-auto"
          >
            {options.map((opt) => {
              const active = opt.value === value;
              return (
                <button
                  key={opt.value}
                  type="button"
                  onClick={() => {
                    onChange(opt.value);
                    setOpen(false);
                  }}
                  className={`w-full flex items-center justify-between gap-2 px-3 py-2 rounded-xl text-[13px] font-bold cursor-pointer transition-colors border-0 text-start ${
                    active
                      ? 'bg-[var(--accent-soft)] text-[var(--accent)]'
                      : 'bg-transparent text-[var(--ink)] hover:bg-[var(--surface-subtle)]'
                  }`}
                >
                  <span className="truncate">{opt.label}</span>
                  {active && <Check className="w-4 h-4 shrink-0" />}
                </button>
              );
            })}
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}

export interface StockSectorFilterOption {
  label: string;
  count: number;
}

export interface StockIndexFilterOption {
  code: string;
  label: string;
  count?: number;
}

type StockFilterTab = 'valuation' | 'sectors' | 'indices';

interface StockFilterPopoverProps {
  shariahOnly: boolean;
  onToggleShariah: (next: boolean) => void;
  filters: StockFilterState;
  onChangeFilters: (updater: (prev: StockFilterState) => StockFilterState) => void;
  sectors: StockSectorFilterOption[];
  indices: StockIndexFilterOption[];
  onResetAll: () => void;
  onOpenLoadData?: () => void;
}

const PE_PRESETS = [
  { value: '', label: 'الكل' },
  { value: '8', label: '≤ 8' },
  { value: '12', label: '≤ 12' },
  { value: '18', label: '≤ 18' },
  { value: '25', label: '≤ 25' },
] as const;

const PB_PRESETS = [
  { value: '', label: 'الكل' },
  { value: '1', label: '≤ 1' },
  { value: '1.5', label: '≤ 1.5' },
  { value: '2.5', label: '≤ 2.5' },
] as const;

const PEG_PRESETS = [
  { value: '', label: 'الكل' },
  { value: '0.8', label: '≤ 0.8' },
  { value: '1', label: '≤ 1' },
  { value: '1.5', label: '≤ 1.5' },
] as const;

const EG_PRESETS = [
  { value: '', label: 'الكل' },
  { value: '10', label: '≥ 10%' },
  { value: '20', label: '≥ 20%' },
  { value: '35', label: '≥ 35%' },
] as const;

const RG_PRESETS = [
  { value: '', label: 'الكل' },
  { value: '10', label: '≥ 10%' },
  { value: '20', label: '≥ 20%' },
] as const;

/** Unified, one-tap animated filter popover for Stocks (zero typing inputs). */
export function StockFilterPopover({
  shariahOnly,
  onToggleShariah,
  filters,
  onChangeFilters,
  sectors,
  indices,
  onResetAll,
  onOpenLoadData,
}: StockFilterPopoverProps) {
  const [open, setOpen] = useState(false);
  const [btnHovered, setBtnHovered] = useState(false);
  const [tab, setTab] = useState<StockFilterTab>('valuation');
  const [query, setQuery] = useState('');
  const rootRef = useRef<HTMLDivElement>(null);
  const triggerRef = useRef<HTMLButtonElement>(null);
  const searchRef = useRef<HTMLInputElement>(null);
  const [popoverPos, setPopoverPos] = useState<{
    top: number;
    left: number;
    width: number;
    maxHeight: number;
  } | null>(null);

  const updatePopoverPosition = useCallback(() => {
    const el = triggerRef.current;
    if (!el) return;
    const margin = 12;
    const vw = window.innerWidth;
    const vh = window.innerHeight;
    const rect = el.getBoundingClientRect();
    const width = Math.min(410, vw - margin * 2);
    const left = Math.max(margin, Math.min(rect.right - width, vw - width - margin));
    const top = Math.max(margin, Math.min(rect.bottom + 8, vh - 260));
    const maxHeight = Math.max(240, vh - top - margin);
    setPopoverPos({ top, left, width, maxHeight });
  }, []);

  useLayoutEffect(() => {
    if (!open) return;
    updatePopoverPosition();
  }, [open, updatePopoverPosition]);

  useEffect(() => {
    if (!open) return;
    const onPointerDown = (e: MouseEvent) => {
      if (rootRef.current && !rootRef.current.contains(e.target as Node)) {
        setOpen(false);
      }
    };
    const onKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') setOpen(false);
    };
    document.addEventListener('mousedown', onPointerDown);
    document.addEventListener('keydown', onKeyDown);
    window.addEventListener('resize', updatePopoverPosition);
    window.addEventListener('scroll', updateMenuScrollOrResize, { passive: true });
    function updateMenuScrollOrResize() {
      updatePopoverPosition();
    }
    return () => {
      document.removeEventListener('mousedown', onPointerDown);
      document.removeEventListener('keydown', onKeyDown);
      window.removeEventListener('resize', updatePopoverPosition);
      window.removeEventListener('scroll', updateMenuScrollOrResize);
    };
  }, [open, updatePopoverPosition]);

  useEffect(() => {
    setQuery('');
    if (open && (tab === 'sectors' || tab === 'indices')) {
      const id = window.setTimeout(() => searchRef.current?.focus(), 40);
      return () => window.clearTimeout(id);
    }
  }, [open, tab]);

  const valuationCount =
    (shariahOnly ? 1 : 0) +
    (filters.undervaluedOnly ? 1 : 0) +
    (filters.maxPe ? 1 : 0) +
    (filters.maxPb ? 1 : 0) +
    (filters.maxPeg ? 1 : 0) +
    (filters.minEarningsGrowth ? 1 : 0) +
    (filters.minRevenueGrowth ? 1 : 0);

  const activeCount = valuationCount + (filters.sector ? 1 : 0) + (filters.indexCode ? 1 : 0);

  const q = query.trim().toLowerCase();
  const filteredSectors = useMemo(
    () => (q ? sectors.filter((s) => s.label.toLowerCase().includes(q)) : sectors),
    [sectors, q]
  );
  const filteredIndices = useMemo(
    () =>
      q
        ? indices.filter(
            (i) => i.code.toLowerCase().includes(q) || i.label.toLowerCase().includes(q)
          )
        : indices,
    [indices, q]
  );

  const maxSectorCount = useMemo(
    () => Math.max(1, ...sectors.map((s) => s.count)),
    [sectors]
  );

  return (
    <div ref={rootRef} className="relative">
      <button
        ref={triggerRef}
        type="button"
        aria-haspopup="dialog"
        aria-expanded={open}
        onClick={() => {
          const next = !open;
          if (next) onOpenLoadData?.();
          setOpen(next);
        }}
        onMouseEnter={() => setBtnHovered(true)}
        onMouseLeave={() => setBtnHovered(false)}
        className={`h-[40px] inline-flex items-center gap-1.5 px-3.5 rounded-xl border text-[13px] font-bold whitespace-nowrap cursor-pointer active:scale-[0.97] transition-all ${
          open || activeCount > 0
            ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
            : 'border-[var(--border)] bg-[var(--surface)] text-[var(--ink-secondary)] hover:border-[var(--border-strong)] hover:text-[var(--ink)]'
        }`}
      >
        <motion.span
          className="inline-flex shrink-0"
          animate={{ rotate: open ? 45 : btnHovered ? 90 : 0 }}
          transition={{ type: 'spring', stiffness: 360, damping: 22 }}
        >
          <Plus className="w-4 h-4" />
        </motion.span>
        <span>فلاتر</span>
        {activeCount > 0 && (
          <span className="px-1.5 py-0.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[11px] num-ltr leading-none">
            {activeCount}
          </span>
        )}
        <motion.span
          animate={{ rotate: open ? 180 : 0 }}
          transition={{ duration: 0.16, ease: [0.16, 1, 0.3, 1] }}
          className="inline-flex opacity-80"
        >
          <ChevronDown className="w-3.5 h-3.5" />
        </motion.span>
      </button>

      <AnimatePresence>
        {open && popoverPos && (
          <motion.div
            initial={{ opacity: 0, y: -6, scale: 0.98 }}
            animate={{ opacity: 1, y: 0, scale: 1 }}
            exit={{ opacity: 0, y: -4, scale: 0.98 }}
            transition={{ duration: 0.16, ease: [0.16, 1, 0.3, 1] }}
            style={{
              top: popoverPos.top,
              left: popoverPos.left,
              width: popoverPos.width,
              maxHeight: popoverPos.maxHeight,
            }}
            className="fixed z-50 flex flex-col rounded-2xl bg-[var(--surface)] border border-[var(--border-strong)] shadow-2xl overflow-hidden"
          >
            {/* Header */}
            <div className="flex items-center justify-between px-3.5 py-2.5 border-b border-[var(--border)] bg-[var(--surface-subtle)] shrink-0">
              <strong className="text-[13px] font-extrabold text-[var(--ink)]">تصفية الأسهم</strong>
              <div className="flex items-center gap-2">
                {activeCount > 0 && (
                  <button
                    type="button"
                    onClick={onResetAll}
                    className="text-[11.5px] font-bold text-[var(--bad)] hover:underline cursor-pointer bg-transparent border-0"
                  >
                    مسح الكل
                  </button>
                )}
                <button
                  type="button"
                  onClick={() => setOpen(false)}
                  aria-label="إغلاق الفلاتر"
                  className="group p-1 rounded-lg text-[var(--ink-muted)] hover:text-[var(--ink)] hover:bg-[var(--surface)] cursor-pointer transition-colors bg-transparent border-0"
                >
                  <X className="w-4 h-4 transition-transform duration-200 group-hover:rotate-90" />
                </button>
              </div>
            </div>

            {/* 3 Animated Section Tabs */}
            <div className="px-3 pt-2.5 pb-2 border-b border-[var(--border)] bg-[var(--surface-subtle)] shrink-0">
              <div className="grid grid-cols-3 gap-1 p-1 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
                {(
                  [
                    { id: 'valuation', label: 'الشرعية والتقييم', badge: valuationCount },
                    { id: 'sectors', label: `القطاعات (${sectors.length})`, badge: filters.sector ? 1 : 0 },
                    { id: 'indices', label: `المؤشرات (${indices.length})`, badge: filters.indexCode ? 1 : 0 },
                  ] as const
                ).map((t) => {
                  const active = tab === t.id;
                  return (
                    <button
                      key={t.id}
                      type="button"
                      onClick={() => setTab(t.id)}
                      className={`relative py-1.5 px-2 rounded-lg text-[11px] sm:text-[11.5px] font-bold cursor-pointer transition-colors inline-flex items-center justify-center gap-1 border-0 ${
                        active ? 'text-[var(--accent-fg)]' : 'bg-transparent text-[var(--ink-muted)] hover:text-[var(--ink)]'
                      }`}
                    >
                      {active && (
                        <motion.span
                          layoutId="stock-filter-tab"
                          transition={{ duration: 0.18, ease: [0.16, 1, 0.3, 1] }}
                          className="absolute inset-0 rounded-lg bg-[var(--accent)]"
                        />
                      )}
                      <span className="relative z-10">{t.label}</span>
                      {t.badge > 0 && !active && (
                        <span className="relative z-10 w-1.5 h-1.5 rounded-full bg-[var(--accent)]" />
                      )}
                    </button>
                  );
                })}
              </div>

              {(tab === 'sectors' || tab === 'indices') && (
                <div className="mt-2 flex items-center gap-2 px-3 py-1.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] focus-within:border-[var(--accent)]">
                  <Search className="w-3.5 h-3.5 text-[var(--ink-muted)] shrink-0" />
                  <input
                    ref={searchRef}
                    type="text"
                    value={query}
                    onChange={(e) => setQuery(e.target.value)}
                    placeholder={tab === 'sectors' ? 'ابحث عن قطاع...' : 'ابحث عن مؤشر...'}
                    className="w-full bg-transparent outline-none text-[12.5px] text-[var(--ink)] placeholder:text-[var(--ink-muted)]"
                  />
                  {query && (
                    <button
                      type="button"
                      onClick={() => setQuery('')}
                      aria-label="مسح البحث"
                      className="text-[var(--ink-muted)] hover:text-[var(--ink)] cursor-pointer bg-transparent border-0"
                    >
                      <X className="w-3.5 h-3.5" />
                    </button>
                  )}
                </div>
              )}
            </div>

            {/* Body */}
            <div className="min-h-0 flex-1 overflow-y-auto p-3">
              {tab === 'valuation' && (
                <div className="flex flex-col gap-3.5">
                  {/* Shariah Control */}
                  <div>
                    <div className="flex items-center gap-1.5 text-[11.5px] font-extrabold text-[var(--ink-muted)] mb-2">
                      <ShieldCheck className="w-3.5 h-3.5 text-[var(--accent)]" />
                      <span>التوافق الشرعي والقيمة العادلة</span>
                    </div>
                    <div className="grid grid-cols-2 gap-1 p-1 rounded-xl bg-[var(--bg)] border border-[var(--border)] mb-2">
                      {(
                        [
                          { id: false, label: 'كل الأسهم' },
                          { id: true, label: 'متوافق شرعياً فقط' },
                        ] as const
                      ).map((opt) => {
                        const active = shariahOnly === opt.id;
                        return (
                          <button
                            key={String(opt.id)}
                            type="button"
                            onClick={() => onToggleShariah(opt.id)}
                            className={`py-1.5 px-2 rounded-lg text-[12px] font-bold cursor-pointer transition-colors border-0 ${
                              active
                                ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                                : 'bg-transparent text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                            }`}
                          >
                            {opt.label}
                          </button>
                        );
                      })}
                    </div>

                    <button
                      type="button"
                      onClick={() =>
                        onChangeFilters((p) => ({ ...p, undervaluedOnly: !p.undervaluedOnly }))
                      }
                      className={`w-full flex items-center justify-between px-3 py-2 rounded-xl border text-[12px] font-bold cursor-pointer transition-colors ${
                        filters.undervaluedOnly
                          ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                          : 'border-[var(--border)] bg-[var(--bg)] text-[var(--ink)] hover:border-[var(--border-strong)]'
                      }`}
                    >
                      <span>أقل من القيمة العادلة فقط</span>
                      <span
                        className={`w-4 h-4 rounded-[5px] border grid place-items-center shrink-0 ${
                          filters.undervaluedOnly
                            ? 'bg-[var(--accent)] border-[var(--accent)] text-[var(--accent-fg)]'
                            : 'border-[var(--border-strong)] bg-[var(--surface)]'
                        }`}
                      >
                        {filters.undervaluedOnly && <Check className="w-3 h-3" />}
                      </span>
                    </button>
                  </div>

                  {/* Preset Pill Groups (Zero typing!) */}
                  <div className="flex flex-col gap-2.5 pt-2 border-t border-[var(--border)]">
                    <div className="flex items-center gap-1.5 text-[11.5px] font-extrabold text-[var(--ink-muted)]">
                      <SlidersHorizontal className="w-3.5 h-3.5 text-[var(--accent)]" />
                      <span>مضاعفات التقييم والنمو</span>
                    </div>

                    <PresetRow
                      title="مضاعف الربحية P/E"
                      value={filters.maxPe}
                      presets={PE_PRESETS}
                      onSelect={(v) => onChangeFilters((p) => ({ ...p, maxPe: v }))}
                    />
                    <PresetRow
                      title="مضاعف القيمة الدفترية P/B"
                      value={filters.maxPb}
                      presets={PB_PRESETS}
                      onSelect={(v) => onChangeFilters((p) => ({ ...p, maxPb: v }))}
                    />
                    <PresetRow
                      title="نسبة PEG"
                      value={filters.maxPeg}
                      presets={PEG_PRESETS}
                      onSelect={(v) => onChangeFilters((p) => ({ ...p, maxPeg: v }))}
                    />
                    <PresetRow
                      title="نمو الأرباح"
                      value={filters.minEarningsGrowth}
                      presets={EG_PRESETS}
                      onSelect={(v) => onChangeFilters((p) => ({ ...p, minEarningsGrowth: v }))}
                    />
                    <PresetRow
                      title="نمو الإيرادات"
                      value={filters.minRevenueGrowth}
                      presets={RG_PRESETS}
                      onSelect={(v) => onChangeFilters((p) => ({ ...p, minRevenueGrowth: v }))}
                    />
                  </div>
                </div>
              )}

              {tab === 'sectors' && (
                <div className="flex flex-col gap-1.5">
                  {filteredSectors.map((sec) => {
                    const isSelected = filters.sector === sec.label;
                    const pct = Math.max(8, Math.round((sec.count / maxSectorCount) * 100));
                    return (
                      <button
                        key={sec.label}
                        type="button"
                        onClick={() =>
                          onChangeFilters((p) => ({
                            ...p,
                            sector: isSelected ? '' : sec.label,
                          }))
                        }
                        className={`relative overflow-hidden w-full flex items-center justify-between gap-2 px-3 py-2 rounded-xl border text-start text-[12.5px] font-bold cursor-pointer transition-colors ${
                          isSelected
                            ? 'border-[var(--accent)] text-[var(--accent)] bg-[var(--bg)]'
                            : 'border-[var(--border)] text-[var(--ink)] bg-[var(--bg)] hover:border-[var(--border-strong)]'
                        }`}
                      >
                        <motion.span
                          initial={{ width: 0 }}
                          animate={{ width: `${pct}%` }}
                          transition={{ duration: 0.28, ease: [0.16, 1, 0.3, 1] }}
                          className={`absolute inset-y-0 start-0 pointer-events-none ${
                            isSelected ? 'bg-[var(--accent-soft)]/70' : 'bg-[var(--surface-subtle)]/75'
                          }`}
                        />
                        <span className="relative z-10 flex items-center gap-2 min-w-0">
                          <Layers className="w-3.5 h-3.5 shrink-0 opacity-75" />
                          <span className="truncate">{sec.label}</span>
                        </span>
                        <span className="relative z-10 flex items-center gap-1.5 shrink-0">
                          <span className="px-2 py-0.5 rounded-full text-[11px] num-ltr bg-[var(--surface)] text-[var(--ink-muted)] border border-[var(--border)]">
                            {sec.count}
                          </span>
                          <span
                            className={`w-5 h-5 rounded-md grid place-items-center ${
                              isSelected
                                ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                                : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]'
                            }`}
                          >
                            {isSelected ? <Check className="w-3.5 h-3.5" /> : <Plus className="w-3.5 h-3.5" />}
                          </span>
                        </span>
                      </button>
                    );
                  })}
                  {filteredSectors.length === 0 && (
                    <div className="py-8 text-center text-[12.5px] text-[var(--ink-muted)]">
                      لا توجد قطاعات مطابقة للبحث «{query}»
                    </div>
                  )}
                </div>
              )}

              {tab === 'indices' && (
                <div className="flex flex-col gap-1.5">
                  {filteredIndices.map((idx) => {
                    const isSelected = filters.indexCode === idx.code;
                    return (
                      <button
                        key={idx.code}
                        type="button"
                        onClick={() =>
                          onChangeFilters((p) => ({
                            ...p,
                            indexCode: isSelected ? '' : idx.code,
                          }))
                        }
                        className={`w-full flex items-center justify-between gap-2.5 px-3 py-2 rounded-xl border text-start text-[12.5px] font-bold cursor-pointer transition-colors ${
                          isSelected
                            ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                            : 'border-[var(--border)] bg-[var(--bg)] text-[var(--ink)] hover:border-[var(--border-strong)]'
                        }`}
                      >
                        <span className="flex items-center gap-2 min-w-0">
                          <BarChart3 className="w-3.5 h-3.5 shrink-0 opacity-75" />
                          <span className="truncate">{idx.label}</span>
                          <span className="num-ltr text-[11px] opacity-75 shrink-0">{idx.code}</span>
                        </span>
                        <span className="flex items-center gap-1.5 shrink-0">
                          {idx.count != null && (
                            <span className="px-2 py-0.5 rounded-full text-[11px] num-ltr bg-[var(--surface)] text-[var(--ink-muted)] border border-[var(--border)]">
                              {idx.count}
                            </span>
                          )}
                          <span
                            className={`w-5 h-5 rounded-md grid place-items-center ${
                              isSelected
                                ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                                : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]'
                            }`}
                          >
                            {isSelected ? <Check className="w-3.5 h-3.5" /> : <Plus className="w-3.5 h-3.5" />}
                          </span>
                        </span>
                      </button>
                    );
                  })}
                  {filteredIndices.length === 0 && (
                    <div className="py-8 text-center text-[12.5px] text-[var(--ink-muted)]">
                      لا توجد مؤشرات مطابقة للبحث «{query}»
                    </div>
                  )}
                </div>
              )}
            </div>
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}

interface SearchInputProps {
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
  className?: string;
  inputClassName?: string;
  inputRef?: React.RefObject<HTMLInputElement | null>;
  autoFocus?: boolean;
  ariaLabel?: string;
}

/** Unified, smooth-animated search pill with zero inner outline and animated clear button. */
export function SearchInput({
  value,
  onChange,
  placeholder = 'ابحث بالاسم أو الكود...',
  className = '',
  inputClassName = '',
  inputRef,
  autoFocus = false,
  ariaLabel,
}: SearchInputProps) {
  return (
    <div
      className={`group h-[40px] flex items-center gap-2 px-3 rounded-xl bg-[var(--surface)] border border-[var(--border)] hover:border-[var(--border-strong)] focus-within:border-[var(--accent)] focus-within:shadow-[0_0_0_3px_var(--accent-soft)] transition-[border-color,box-shadow,width,background-color] duration-200 ease-[var(--ease-ui)] ${className}`}
    >
      <Search className="w-4 h-4 text-[var(--ink-muted)] group-focus-within:text-[var(--accent)] group-focus-within:scale-110 transition-all duration-200 shrink-0" />
      <input
        ref={inputRef}
        type="text"
        autoFocus={autoFocus}
        value={value}
        onChange={(e) => onChange(e.target.value)}
        placeholder={placeholder}
        aria-label={ariaLabel ?? placeholder}
        className={`search-input-bare w-full min-w-0 bg-transparent border-0 text-[13px] text-[var(--ink)] placeholder:text-[var(--ink-muted)] ${inputClassName}`}
      />
      <AnimatePresence initial={false}>
        {value && (
          <motion.button
            key="search-clear"
            type="button"
            initial={{ opacity: 0, scale: 0.7 }}
            animate={{ opacity: 1, scale: 1 }}
            exit={{ opacity: 0, scale: 0.7 }}
            transition={{ duration: 0.14 }}
            onClick={() => onChange('')}
            aria-label="مسح البحث"
            className="p-0.5 rounded-md text-[var(--ink-muted)] hover:text-[var(--ink)] hover:bg-[var(--surface-subtle)] cursor-pointer transition-colors shrink-0"
          >
            <X className="w-3.5 h-3.5" />
          </motion.button>
        )}
      </AnimatePresence>
    </div>
  );
}

function PresetRow({
  title,
  value,
  presets,
  onSelect,
}: {
  title: string;
  value: string;
  presets: ReadonlyArray<{ value: string; label: string }>;
  onSelect: (v: string) => void;
}) {
  return (
    <div className="flex flex-col gap-1">
      <span className="text-[11px] font-bold text-[var(--ink-secondary)]">{title}</span>
      <div className="flex flex-wrap gap-1">
        {presets.map((p) => {
          const active = value === p.value;
          return (
            <button
              key={p.label}
              type="button"
              onClick={() => onSelect(p.value)}
              className={`num-ltr px-2.5 py-1 rounded-lg text-[11.5px] font-bold cursor-pointer transition-colors border ${
                active
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)] border-[var(--accent)]'
                  : 'bg-[var(--bg)] text-[var(--ink-secondary)] border-[var(--border)] hover:border-[var(--border-strong)] hover:text-[var(--ink)]'
              }`}
            >
              {p.label}
            </button>
          );
        })}
      </div>
    </div>
  );
}
