'use client';

import React from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { Search, X } from 'lucide-react';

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
