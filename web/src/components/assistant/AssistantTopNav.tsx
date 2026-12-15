'use client';

import React from 'react';
import Link from 'next/link';
import {
  Building2,
  Calculator,
  CheckCircle2,
  ChevronLeft,
  Compass,
  Flame,
  Printer,
  RefreshCw,
  RotateCcw,
  Target,
} from 'lucide-react';
import { BrandMark } from '@/components/BrandMark';
import type { DashTab } from '@/components/assistant/types';

interface AssistantTopNavProps {
  dashTab: DashTab;
  onSelectTab: (tab: DashTab) => void;
  onOpenTour: () => void;
  onResetWizard: () => void;
}

const TABS: ReadonlyArray<{ id: DashTab; label: string; icon: React.ComponentType<{ className?: string }> }> = [
  { id: 'plan', label: 'خطتك والصناديق', icon: CheckCircle2 },
  { id: 'holdings', label: 'محفظتي وإعادة التوازن', icon: RefreshCw },
  { id: 'financing', label: 'كاش vs تقسيط', icon: Calculator },
  { id: 'realestate', label: 'شراء شقة vs إيجار', icon: Building2 },
  { id: 'inflation', label: 'حاسبة التضخم', icon: Flame },
  { id: 'goal', label: 'محاكي الأهداف', icon: Target },
];

export function AssistantTopNav({
  dashTab,
  onSelectTab,
  onOpenTour,
  onResetWizard,
}: AssistantTopNavProps) {
  return (
    <header className="no-print sticky top-0 z-30 bg-[var(--surface)]/95 backdrop-blur-md border-b border-[var(--border)] w-full max-w-full">
      <div className="max-w-[1160px] mx-auto px-3 sm:px-6 lg:px-8 pt-3 pb-2 flex flex-col gap-2.5 min-w-0">
        {/* Top Row: Brand + Quick Actions */}
        <div className="flex items-center justify-between gap-2 min-w-0">
          <div className="flex items-center gap-2.5 min-w-0">
            <Link href="/" className="no-underline shrink-0">
              <BrandMark compact />
            </Link>
            <span className="hidden sm:inline-block text-[12px] font-extrabold text-[var(--accent)] px-2.5 py-0.5 rounded-full bg-[var(--accent-soft)] truncate">
              المساعد الاقتصادي الشخصي
            </span>
          </div>

          <div className="flex items-center gap-1.5 shrink-0">
            <button
              type="button"
              onClick={onOpenTour}
              className="inline-flex items-center gap-1 px-2.5 sm:px-3 py-1.5 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[12px] font-bold cursor-pointer hover:opacity-90 transition-opacity"
            >
              <Compass className="w-3.5 h-3.5" />
              <span>جولة الشرح</span>
            </button>
            <button
              type="button"
              onClick={onResetWizard}
              className="inline-flex items-center gap-1 px-2.5 sm:px-3 py-1.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[12px] font-bold cursor-pointer hover:border-[var(--accent)] transition-colors"
            >
              <RotateCcw className="w-3.5 h-3.5" />
              <span className="hidden sm:inline">تحديث بياناتي</span>
              <span className="sm:hidden">تعديل</span>
            </button>
            <button
              type="button"
              onClick={() => window.print()}
              aria-label="طباعة الخطة"
              className="hidden sm:inline-flex items-center gap-1 px-3 py-1.5 rounded-full border border-[var(--border)] bg-[var(--bg)] text-[var(--ink-secondary)] text-[12px] font-bold cursor-pointer hover:text-[var(--ink)]"
            >
              <Printer className="w-3.5 h-3.5" />
              <span>طباعة</span>
            </button>
            <Link
              href="/"
              className="hidden lg:inline-flex items-center gap-1 px-3 py-1.5 rounded-full border border-[var(--border)] bg-[var(--bg)] text-[var(--ink-secondary)] hover:text-[var(--ink)] text-[12px] font-bold no-underline"
            >
              <span>الرئيسية</span>
              <ChevronLeft className="w-3.5 h-3.5" />
            </Link>
          </div>
        </div>

        {/* Horizontal Scrollable Pill Tabs on mobile, wrapped cleanly on desktop */}
        <nav
          aria-label="أقسام المساعد الاقتصادي"
          className="flex items-center gap-1.5 overflow-x-auto lg:flex-wrap lg:overflow-visible pb-1 no-scrollbar min-w-0"
        >
          {TABS.map((t) => {
            const Icon = t.icon;
            const active = dashTab === t.id;
            return (
              <button
                key={t.id}
                type="button"
                onClick={() => onSelectTab(t.id)}
                className={`inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full text-[12.5px] font-bold whitespace-nowrap shrink-0 cursor-pointer transition-colors ${
                  active
                    ? 'bg-[var(--accent)] text-[var(--accent-fg)] shadow-sm'
                    : 'bg-[var(--bg)] border border-[var(--border)] text-[var(--ink-secondary)] hover:text-[var(--ink)] hover:border-[var(--border-strong)]'
                }`}
              >
                <Icon className="w-3.5 h-3.5 shrink-0" />
                <span>{t.label}</span>
              </button>
            );
          })}
        </nav>
      </div>
    </header>
  );
}
