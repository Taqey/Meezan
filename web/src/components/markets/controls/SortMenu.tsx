'use client';

import React, { useCallback, useEffect, useLayoutEffect, useRef, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { Check, ChevronDown } from 'lucide-react';
import { SortDirectionArrow } from '@/components/AnimatedIcons';
import type { SortDir } from '@/lib/stock-valuation';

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
