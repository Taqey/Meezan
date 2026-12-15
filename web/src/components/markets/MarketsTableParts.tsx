'use client';

import React from 'react';
import { motion } from 'framer-motion';
import { ArrowUpDown } from 'lucide-react';
import { SortDirectionArrow } from '@/components/AnimatedIcons';
import type { SortDir } from '@/lib/stock-valuation';

export function SortableTh({
  label,
  active,
  dir,
  onClick,
  className = '',
}: {
  label: string;
  active: boolean;
  dir: SortDir;
  onClick: () => void;
  className?: string;
}) {
  return (
    <th className={`py-2.5 px-1.5 sm:py-3 sm:px-4 text-start ${className}`}>
      <button
        type="button"
        onClick={onClick}
        className={`group inline-flex items-center gap-1 font-bold cursor-pointer bg-transparent border-0 p-0 text-inherit hover:text-[var(--ink)] ${
          active ? 'text-[var(--accent)]' : ''
        }`}
      >
        <span>{label}</span>
        {active ? (
          <SortDirectionArrow dir={dir} className="w-3.5 h-3.5" />
        ) : (
          <ArrowUpDown className="w-3 h-3 opacity-45 shrink-0 transition-transform duration-200 group-hover:scale-110" />
        )}
      </button>
    </th>
  );
}

export function FundsTableSkeletonRows({ rows = 8 }: { rows?: number }) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <motion.tr
          key={`fsk-${i}`}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.26, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
          className="border-b border-[var(--border)] last:border-b-0"
        >
          <td className="py-2.5 px-1 sm:py-3 sm:px-4 text-center">
            <div className="w-4 h-4 mx-auto rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="flex items-center gap-2 sm:gap-3">
              <div className="w-10 h-10 sm:w-11 sm:h-11 rounded-xl bg-[var(--surface-subtle)] animate-pulse shrink-0" />
              <div className="flex flex-col gap-1.5 flex-1 min-w-0">
                <div className="h-3.5 w-36 max-w-full rounded bg-[var(--surface-subtle)] animate-pulse" />
                <div className="h-3 w-24 rounded bg-[var(--surface-subtle)] animate-pulse" />
              </div>
            </div>
          </td>
          <td className="py-3 px-4 hidden sm:table-cell">
            <div className="h-6 w-20 rounded-full bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-3 px-4 hidden lg:table-cell">
            <div className="h-4 w-14 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="h-4 w-14 rounded bg-[var(--surface-subtle)] animate-pulse ms-auto sm:ms-0" />
          </td>
          <td className="py-3 px-4 hidden md:table-cell">
            <div className="h-4 w-12 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-3 px-4 hidden sm:table-cell">
            <div className="w-4 h-4 ms-auto rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
        </motion.tr>
      ))}
    </>
  );
}

export function StocksTableSkeletonRows({ rows = 8 }: { rows?: number }) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <motion.tr
          key={`ssk-${i}`}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.26, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
          className="border-b border-[var(--border)] last:border-b-0"
        >
          <td className="py-2.5 px-2 sm:py-3 sm:px-4">
            <div className="flex items-center gap-2.5">
              <div className="w-10 h-10 rounded-xl bg-[var(--surface-subtle)] animate-pulse shrink-0" />
              <div className="flex flex-col gap-1.5 min-w-0">
                <div className="h-3.5 w-28 sm:w-32 rounded bg-[var(--surface-subtle)] animate-pulse" />
                <div className="h-3 w-12 rounded bg-[var(--surface-subtle)] animate-pulse" />
              </div>
            </div>
          </td>
          <td className="py-3 px-4 hidden sm:table-cell">
            <div className="h-3.5 w-20 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="h-4 w-12 sm:w-14 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="h-4 w-11 sm:w-12 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-3 px-4 hidden lg:table-cell">
            <div className="h-4 w-16 rounded bg-[var(--surface-subtle)] animate-pulse" />
          </td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4">
            <div className="flex justify-end gap-1.5 sm:gap-2">
              <div className="w-5 h-5 rounded bg-[var(--surface-subtle)] animate-pulse" />
              <div className="w-5 h-5 rounded bg-[var(--surface-subtle)] animate-pulse" />
            </div>
          </td>
        </motion.tr>
      ))}
    </>
  );
}

export function IndicesTableSkeletonRows({ rows = 6 }: { rows?: number }) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <motion.tr
          key={`isk-${i}`}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.26, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
          className="border-b border-[var(--border)] last:border-b-0"
        >
          <td className="py-2.5 px-2 sm:py-3 sm:px-4"><div className="h-4 w-28 sm:w-36 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4"><div className="h-4 w-14 sm:w-16 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-3 px-4 hidden lg:table-cell"><div className="h-4 w-20 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4"><div className="h-4 w-12 sm:w-14 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-3 px-4 hidden lg:table-cell"><div className="h-4 w-10 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-1.5 sm:py-3 sm:px-4"><div className="w-4 h-4 ms-auto rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
        </motion.tr>
      ))}
    </>
  );
}

export function SectorsTableSkeletonRows({ rows = 8 }: { rows?: number }) {
  return (
    <>
      {Array.from({ length: rows }).map((_, i) => (
        <motion.tr
          key={`secsk-${i}`}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.26, delay: i * 0.032, ease: [0.16, 1, 0.3, 1] }}
          className="border-b border-[var(--border)] last:border-b-0"
        >
          <td className="py-2.5 px-2.5 sm:py-3 sm:px-4"><div className="h-4 w-28 sm:w-36 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-2 sm:py-3 sm:px-4"><div className="h-4 w-10 sm:w-12 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
          <td className="py-2.5 px-2 sm:py-3 sm:px-4"><div className="h-4 w-14 sm:w-16 rounded bg-[var(--surface-subtle)] animate-pulse" /></td>
        </motion.tr>
      ))}
    </>
  );
}
