'use client';

import React, { useEffect, useState } from 'react';
import dynamic from 'next/dynamic';
import { AnimatePresence, motion } from 'framer-motion';
import {
  AnimatedCalculatorIcon,
  AnimatedHeartIcon,
  AnimatedPieChartIcon,
  AnimatedShieldCheckIcon,
} from '@/components/AnimatedIcons';
import { PurificationTab } from '@/components/tools/PurificationTab';
import { ShariahStandardsTab } from '@/components/tools/ShariahStandardsTab';
import { FavoritesTab } from '@/components/tools/FavoritesTab';
import { useFavoriteTickers } from '@/hooks/tools/useFavoriteTickers';

const PortfolioOptimizer = dynamic(
  () => import('@/components/tools/PortfolioOptimizer').then((m) => m.PortfolioOptimizer),
  {
    ssr: false,
    loading: () => (
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8 text-center text-[14px] text-[var(--ink-muted)]">
        جاري تحميل محرك تحسين المحفظة...
      </div>
    ),
  }
);

type ToolsTab = 'purification' | 'optimizer' | 'shariah' | 'favorites';

export default function ToolsPage() {
  const [tab, setTab] = useState<ToolsTab>('purification');
  const [hoveredTab, setHoveredTab] = useState<ToolsTab | null>(null);
  const { favs, removeFav } = useFavoriteTickers();

  useEffect(() => {
    void Promise.resolve().then(() => {
      try {
        const paramTab = new URLSearchParams(window.location.search).get('tab');
        if (
          paramTab === 'purification' ||
          paramTab === 'optimizer' ||
          paramTab === 'shariah' ||
          paramTab === 'favorites'
        ) {
          setTab(paramTab);
        }
      } catch {
        // ignore
      }
    });
  }, []);

  return (
    <div className="max-w-[1240px] mx-auto px-4 sm:px-6 py-9">
      <header className="mb-6">
        <h1 className="text-[clamp(26px,3.2vw,36px)] font-extrabold m-0 mb-2">أدوات المستثمر والشرعية</h1>
        <p className="text-[15px] text-[var(--ink-secondary)] m-0">
          احسب مبلغ التطهير بدقة حسب المنهج المعتمد، وراجع جدول المعايير الشرعية، وتابع قائمة أسهمك المفضلة.
        </p>
      </header>

      <div className="inline-flex flex-wrap gap-1 p-1 rounded-2xl bg-[var(--surface)] border border-[var(--border)] mb-7">
        {(
          [
            { id: 'purification', label: 'حاسبة التطهير', icon: AnimatedCalculatorIcon },
            { id: 'optimizer', label: 'تكوين المحفظة (SIM / CCM)', icon: AnimatedPieChartIcon },
            { id: 'shariah', label: 'المعايير الشرعية', icon: AnimatedShieldCheckIcon },
            { id: 'favorites', label: `المفضلة (${favs.length})`, icon: AnimatedHeartIcon },
          ] as const
        ).map((t) => {
          const Icon = t.icon;
          const active = tab === t.id;
          const hovered = hoveredTab === t.id;
          return (
            <button
              key={t.id}
              type="button"
              onMouseEnter={() => setHoveredTab(t.id)}
              onMouseLeave={() => setHoveredTab(null)}
              onClick={() => setTab(t.id)}
              className={`relative inline-flex items-center gap-1.5 px-4 py-2 rounded-xl text-[13.5px] font-bold cursor-pointer ${
                active ? 'text-[var(--accent-fg)]' : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
              }`}
            >
              {active && (
                <motion.span
                  layoutId="tools-tab-pill"
                  transition={{ type: 'spring', stiffness: 380, damping: 30 }}
                  className="absolute inset-0 rounded-xl bg-[var(--accent)]"
                />
              )}
              <Icon hovered={hovered} active={active} className="w-4 h-4 relative z-10" />
              <span className="relative z-10">{t.label}</span>
            </button>
          );
        })}
      </div>

      <AnimatePresence mode="wait">
        <motion.div
          key={tab}
          initial={{ opacity: 0, y: 10 }}
          animate={{ opacity: 1, y: 0 }}
          exit={{ opacity: 0, y: -6 }}
          transition={{ duration: 0.22, ease: [0.22, 1, 0.36, 1] }}
        >
          {tab === 'purification' && <PurificationTab />}
          {tab === 'optimizer' && <PortfolioOptimizer />}
          {tab === 'shariah' && <ShariahStandardsTab />}
          {tab === 'favorites' && <FavoritesTab favs={favs} onRemoveFav={removeFav} />}
        </motion.div>
      </AnimatePresence>
    </div>
  );
}
