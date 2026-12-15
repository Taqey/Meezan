'use client';

import React from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import {
  Calculator,
  ChevronLeft,
  Compass,
  PieChart,
  Printer,
  Receipt,
  RefreshCw,
  SlidersHorizontal,
} from 'lucide-react';
import { BrandMark } from '@/components/BrandMark';
import { SNAPPY_SPRING } from '@/components/motion/MeezanMotion';
import type { DashTab } from '@/components/assistant/types';

interface AssistantTopNavProps {
  dashTab: DashTab;
  investorTypeAr: string;
  sScore: number;
  onSelectTab: (tab: DashTab) => void;
  onOpenTour: () => void;
  onResetWizard: () => void;
}

const TABS: ReadonlyArray<{
  id: DashTab;
  label: string;
  icon: React.ComponentType<{ className?: string }>;
}> = [
  { id: 'plan', label: 'خطتي', icon: PieChart },
  { id: 'expenses', label: 'مصاريفي', icon: Receipt },
  { id: 'holdings', label: 'محفظتي', icon: RefreshCw },
  { id: 'calculators', label: 'الحاسبات', icon: Calculator },
];

export function AssistantTopNav({
  dashTab,
  investorTypeAr,
  sScore,
  onSelectTab,
  onOpenTour,
  onResetWizard,
}: AssistantTopNavProps) {
  return (
    <header className="no-print sticky top-0 z-30 bg-[var(--surface)]/92 backdrop-blur-xl border-b border-[var(--border)] w-full max-w-full">
      <div className="max-w-[1160px] mx-auto px-3 sm:px-6 lg:px-8 py-2.5 flex flex-col gap-2.5 min-w-0">
        {/* Clean App Top Row */}
        <div className="flex items-center justify-between gap-2 min-w-0">
          <div className="flex items-center gap-2.5 min-w-0">
            <Link href="/" className="no-underline shrink-0">
              <BrandMark compact />
            </Link>
            <span className="hidden sm:inline-flex items-center gap-1.5 text-[11.5px] font-bold px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] truncate">
              <span>{investorTypeAr}</span>
              <span className="num-ltr font-extrabold">· {sScore}/100</span>
            </span>
          </div>

          <div className="flex items-center gap-1.5 shrink-0">
            <button
              type="button"
              onClick={onOpenTour}
              className="inline-flex items-center gap-1 px-2.5 sm:px-3 py-1.5 rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] text-[12px] font-bold cursor-pointer hover:opacity-90 transition-opacity"
            >
              <Compass className="w-3.5 h-3.5" />
              <span>الجولة</span>
            </button>
            <button
              type="button"
              onClick={onResetWizard}
              className="inline-flex items-center gap-1 px-2.5 sm:px-3 py-1.5 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[var(--ink-secondary)] hover:text-[var(--ink)] text-[12px] font-bold cursor-pointer transition-colors"
            >
              <SlidersHorizontal className="w-3.5 h-3.5" />
              <span>تعديل</span>
            </button>
            <button
              type="button"
              onClick={() => window.print()}
              aria-label="طباعة الخطة"
              className="hidden sm:grid w-8 h-8 rounded-xl border border-[var(--border)] bg-[var(--bg)] text-[var(--ink-secondary)] hover:text-[var(--ink)] place-items-center cursor-pointer"
            >
              <Printer className="w-3.5 h-3.5" />
            </button>
            <Link
              href="/"
              className="hidden lg:inline-flex items-center gap-1 px-3 py-1.5 rounded-xl border border-[var(--border)] bg-[var(--bg)] text-[var(--ink-secondary)] hover:text-[var(--ink)] text-[12px] font-bold no-underline"
            >
              <span>الرئيسية</span>
              <ChevronLeft className="w-3.5 h-3.5" />
            </Link>
          </div>
        </div>

        {/* Sleek 4-Column Sliding Segmented Control (No Scrollbar, Zero Clipping) */}
        <nav
          aria-label="أقسام المساعد الاقتصادي"
          className="grid grid-cols-4 gap-1 p-1 rounded-2xl bg-[var(--surface-subtle)] border border-[var(--border)] w-full min-w-0"
        >
          {TABS.map((t) => {
            const Icon = t.icon;
            const active = dashTab === t.id;
            return (
              <button
                key={t.id}
                type="button"
                onClick={() => onSelectTab(t.id)}
                className={`relative flex items-center justify-center gap-1 sm:gap-1.5 py-2 px-0.5 sm:px-3 rounded-xl text-[10.5px] min-[375px]:text-[12px] sm:text-[13px] font-extrabold cursor-pointer transition-colors min-w-0 ${
                  active ? 'text-[var(--ink)]' : 'text-[var(--ink-muted)] hover:text-[var(--ink)]'
                }`}
              >
                {active && (
                  <motion.span
                    layoutId="assistant-active-seg"
                    transition={SNAPPY_SPRING}
                    className="absolute inset-0 rounded-xl bg-[var(--surface)] border border-[var(--border)] shadow-sm"
                  />
                )}
                <Icon className={`relative z-10 w-3 h-3 sm:w-3.5 sm:h-3.5 shrink-0 ${active ? 'text-[var(--accent)]' : ''}`} />
                <span className="relative z-10 truncate">{t.label}</span>
              </button>
            );
          })}
        </nav>
      </div>
    </header>
  );
}
