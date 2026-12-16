'use client';

import React, { useCallback, useEffect, useLayoutEffect, useRef, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { Check, ChevronDown } from 'lucide-react';
import type { SortOption } from './SortMenu';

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
