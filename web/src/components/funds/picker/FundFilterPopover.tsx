'use client';

import React, { useCallback, useEffect, useLayoutEffect, useMemo, useRef, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { Building2, Check, ChevronDown, Landmark, Layers, Plus, ShieldCheck, X } from 'lucide-react';
import { SearchInput } from '@/components/MarketControls';
import type { EntityFilterOption, FundCategoryNodeId, FundCategoryTreeNode, FundEntitySelection } from '@/lib/fund-display';
import { EntityAvatar } from './EntityAvatar';
import { CategoryTreeNodeRow } from './CategoryTreeNodeRow';

export type ShariahMode = 'all' | 'islamic' | 'conventional';
type UnifiedFilterTab = 'types' | 'banks' | 'managers';

interface FundFilterPopoverProps {
  shariahMode: ShariahMode;
  onChangeShariah: (mode: ShariahMode) => void;
  selectedCategories: FundCategoryNodeId[];
  onToggleCategory: (id: FundCategoryNodeId) => void;
  categoryTree: FundCategoryTreeNode[];
  selectedEntity: FundEntitySelection;
  onChangeEntity: (next: FundEntitySelection) => void;
  banks: EntityFilterOption[];
  managers: EntityFilterOption[];
  onResetAll: () => void;
}

/** Unified, CRAP-aligned animated filter popover for Shariah, hierarchical Fund Types, Banks, and Asset Managers. */
export function FundFilterPopover({
  shariahMode,
  onChangeShariah,
  selectedCategories,
  onToggleCategory,
  categoryTree,
  selectedEntity,
  onChangeEntity,
  banks,
  managers,
  onResetAll,
}: FundFilterPopoverProps) {
  const [open, setOpen] = useState(false);
  const [filterBtnHovered, setFilterBtnHovered] = useState(false);
  const [tab, setTab] = useState<UnifiedFilterTab>('types');
  const [query, setQuery] = useState('');
  const [expandedNodes, setExpandedNodes] = useState<Set<FundCategoryNodeId>>(new Set());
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
    window.addEventListener('resize', updatePopoverPosition);
    window.addEventListener('scroll', updatePopoverPosition, { passive: true });
    return () => {
      window.removeEventListener('resize', updatePopoverPosition);
      window.removeEventListener('scroll', updatePopoverPosition);
    };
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
    return () => {
      document.removeEventListener('mousedown', onPointerDown);
      document.removeEventListener('keydown', onKeyDown);
    };
  }, [open]);

  useEffect(() => {
    setQuery('');
    if (open && (tab === 'banks' || tab === 'managers')) {
      const id = window.setTimeout(() => searchRef.current?.focus(), 40);
      return () => window.clearTimeout(id);
    }
  }, [open, tab]);

  const activeCount =
    (shariahMode !== 'all' ? 1 : 0) + selectedCategories.length + (selectedEntity ? 1 : 0);

  const toggleExpandNode = (id: FundCategoryNodeId) => {
    setExpandedNodes((prev) => {
      const next = new Set(prev);
      if (next.has(id)) next.delete(id);
      else next.add(id);
      return next;
    });
  };

  const q = query.trim().toLowerCase();
  const filteredBanks = useMemo(
    () => (q ? banks.filter((b) => b.label.toLowerCase().includes(q) || b.id.includes(q)) : banks),
    [banks, q]
  );
  const filteredManagers = useMemo(
    () => (q ? managers.filter((m) => m.label.toLowerCase().includes(q) || m.id.includes(q)) : managers),
    [managers, q]
  );

  return (
    <div ref={rootRef} className="relative">
      <button
        ref={triggerRef}
        type="button"
        aria-haspopup="dialog"
        aria-expanded={open}
        onClick={() => setOpen((v) => !v)}
        onMouseEnter={() => setFilterBtnHovered(true)}
        onMouseLeave={() => setFilterBtnHovered(false)}
        className={`h-[40px] inline-flex items-center gap-1.5 px-3.5 rounded-xl border text-[13px] font-bold whitespace-nowrap cursor-pointer active:scale-[0.97] transition-all ${
          open || activeCount > 0
            ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
            : 'border-[var(--border)] bg-[var(--surface)] text-[var(--ink-secondary)] hover:border-[var(--border-strong)] hover:text-[var(--ink)]'
        }`}
      >
        <motion.span
          className="inline-flex shrink-0"
          animate={{ rotate: open ? 45 : filterBtnHovered ? 90 : 0 }}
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
              <strong className="text-[13px] font-extrabold text-[var(--ink)]">تصفية الصناديق</strong>
              <div className="flex items-center gap-2">
                {activeCount > 0 && (
                  <button
                    type="button"
                    onClick={onResetAll}
                    className="text-[11.5px] font-bold text-[var(--bad)] hover:underline cursor-pointer"
                  >
                    مسح الكل
                  </button>
                )}
                <button
                  type="button"
                  onClick={() => setOpen(false)}
                  aria-label="إغلاق الفلاتر"
                  className="group p-1 rounded-lg text-[var(--ink-muted)] hover:text-[var(--ink)] hover:bg-[var(--surface)] cursor-pointer transition-colors"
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
                    { id: 'types', label: 'النوع والشرعية', badge: selectedCategories.length + (shariahMode !== 'all' ? 1 : 0) },
                    { id: 'banks', label: `البنوك (${banks.length})`, badge: selectedEntity?.kind === 'bank' ? 1 : 0 },
                    { id: 'managers', label: `الشركات (${managers.length})`, badge: selectedEntity?.kind === 'manager' ? 1 : 0 },
                  ] as const
                ).map((t) => {
                  const active = tab === t.id;
                  return (
                    <button
                      key={t.id}
                      type="button"
                      onClick={() => setTab(t.id)}
                      className={`relative py-1.5 px-2 rounded-lg text-[11.5px] font-bold cursor-pointer transition-colors inline-flex items-center justify-center gap-1 ${
                        active ? 'text-[var(--accent-fg)]' : 'text-[var(--ink-muted)] hover:text-[var(--ink)]'
                      }`}
                    >
                      {active && (
                        <motion.span
                          layoutId="unified-filter-tab"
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

              {(tab === 'banks' || tab === 'managers') && (
                <SearchInput
                  inputRef={searchRef}
                  value={query}
                  onChange={setQuery}
                  placeholder={tab === 'banks' ? 'ابحث عن بنك...' : 'ابحث عن شركة إدارة...'}
                  className="mt-2 !h-[36px] !bg-[var(--bg)]"
                  inputClassName="!text-[12.5px]"
                />
              )}
            </div>

            {/* Body */}
            <div className="min-h-0 flex-1 overflow-y-auto p-3">
              {tab === 'types' && (
                <div className="flex flex-col gap-3.5">
                  {/* Shariah Segmented Control */}
                  <div>
                    <div className="flex items-center gap-1.5 text-[11.5px] font-extrabold text-[var(--ink-muted)] mb-2">
                      <ShieldCheck className="w-3.5 h-3.5 text-[var(--accent)]" />
                      <span>التوافق الشرعي</span>
                    </div>
                    <div className="grid grid-cols-3 gap-1 p-1 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
                      {(
                        [
                          { id: 'all', label: 'الكل' },
                          { id: 'islamic', label: 'شرعي فقط' },
                          { id: 'conventional', label: 'تقليدي' },
                        ] as const
                      ).map((opt) => {
                        const active = shariahMode === opt.id;
                        return (
                          <button
                            key={opt.id}
                            type="button"
                            onClick={() => onChangeShariah(opt.id)}
                            className={`py-1.5 px-2 rounded-lg text-[12px] font-bold cursor-pointer transition-colors ${
                              active
                                ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                                : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                            }`}
                          >
                            {opt.label}
                          </button>
                        );
                      })}
                    </div>
                  </div>

                  {/* Hierarchical Proportional Bar-Graph Fund Category Tree */}
                  <div>
                    <div className="flex items-center justify-between text-[11.5px] font-extrabold text-[var(--ink-muted)] mb-2">
                      <span className="inline-flex items-center gap-1.5">
                        <Layers className="w-3.5 h-3.5 text-[var(--accent)]" />
                        <span>نوع الصندوق (+ للتصنيفات الفرعية)</span>
                      </span>
                      {selectedCategories.length > 0 && (
                        <span className="text-[var(--accent)] num-ltr">{selectedCategories.length} محدد</span>
                      )}
                    </div>

                    <div className="flex flex-col gap-1.5">
                      {categoryTree.map((node) => (
                        <CategoryTreeNodeRow
                          key={node.id}
                          node={node}
                          depth={0}
                          selectedCategories={selectedCategories}
                          expandedNodes={expandedNodes}
                          onToggleExpand={toggleExpandNode}
                          onToggleSelect={onToggleCategory}
                        />
                      ))}
                    </div>
                  </div>
                </div>
              )}

              {tab === 'banks' && (
                <div className="flex flex-col gap-1">
                  {filteredBanks.map((b) => {
                    const isSelected = selectedEntity?.kind === 'bank' && selectedEntity.id === b.id;
                    return (
                      <button
                        key={`bank-${b.id}`}
                        type="button"
                        onClick={() =>
                          onChangeEntity(isSelected ? null : { kind: 'bank', id: b.id })
                        }
                        className={`w-full flex items-center justify-between gap-2.5 px-3 py-2 rounded-xl text-start text-[12.5px] font-bold cursor-pointer transition-colors ${
                          isSelected
                            ? 'bg-[var(--accent-soft)] text-[var(--accent)]'
                            : 'text-[var(--ink)] hover:bg-[var(--surface-subtle)]'
                        }`}
                      >
                        <span className="flex items-center gap-2.5 min-w-0">
                          <EntityAvatar logoPath={b.logoPath} label={b.label} size={24} />
                          <span className="truncate">{b.label}</span>
                        </span>
                        <span className="flex items-center gap-1.5 shrink-0">
                          <span className="px-2 py-0.5 rounded-full text-[11px] num-ltr bg-[var(--bg)] text-[var(--ink-muted)] border border-[var(--border)]">
                            {b.count}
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
                  {filteredBanks.length === 0 && (
                    <div className="py-8 text-center text-[12.5px] text-[var(--ink-muted)]">
                      <Landmark className="w-5 h-5 mx-auto mb-1.5 opacity-60" />
                      لا توجد بنوك مطابقة للبحث «{query}»
                    </div>
                  )}
                </div>
              )}

              {tab === 'managers' && (
                <div className="flex flex-col gap-1">
                  {filteredManagers.map((m) => {
                    const isSelected = selectedEntity?.kind === 'manager' && selectedEntity.id === m.id;
                    return (
                      <button
                        key={`mgr-${m.id}`}
                        type="button"
                        onClick={() =>
                          onChangeEntity(isSelected ? null : { kind: 'manager', id: m.id })
                        }
                        className={`w-full flex items-center justify-between gap-2.5 px-3 py-2 rounded-xl text-start text-[12.5px] font-bold cursor-pointer transition-colors ${
                          isSelected
                            ? 'bg-[var(--accent-soft)] text-[var(--accent)]'
                            : 'text-[var(--ink)] hover:bg-[var(--surface-subtle)]'
                        }`}
                      >
                        <span className="flex items-center gap-2.5 min-w-0">
                          <EntityAvatar logoPath={m.logoPath} label={m.label} size={24} />
                          <span className="truncate">{m.label}</span>
                        </span>
                        <span className="flex items-center gap-1.5 shrink-0">
                          <span className="px-2 py-0.5 rounded-full text-[11px] num-ltr bg-[var(--bg)] text-[var(--ink-muted)] border border-[var(--border)]">
                            {m.count}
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
                  {filteredManagers.length === 0 && (
                    <div className="py-8 text-center text-[12.5px] text-[var(--ink-muted)]">
                      <Building2 className="w-5 h-5 mx-auto mb-1.5 opacity-60" />
                      لا توجد شركات مطابقة للبحث «{query}»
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
