'use client';

import React from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { X } from 'lucide-react';
import type { MarketTab } from '@/components/markets/types';
import {
  getBankFilterOptions,
  getFundCategoryLabel,
  getManagerFilterOptions,
  type FundCategoryNodeId,
  type FundEntitySelection,
} from '@/lib/fund-display';
import { EntityAvatar, type ShariahMode } from '@/components/FundEntityPicker';
import type { StockFilterState } from '@/lib/stock-valuation';

interface MarketsActiveFilterChipsProps {
  tab: MarketTab;
  shariahOnly: boolean;
  stockFilters: StockFilterState;
  fundShariahMode: ShariahMode;
  selectedCategories: FundCategoryNodeId[];
  selectedEntity: FundEntitySelection;
  activeFundFilterCount: number;
  onClearStockShariah: () => void;
  onClearStockSector: () => void;
  onClearStockIndex: () => void;
  onClearFundShariah: () => void;
  onRemoveFundCategory: (id: FundCategoryNodeId) => void;
  onClearFundEntity: () => void;
  onClearAllFundFilters: () => void;
}

export function MarketsActiveFilterChips({
  tab,
  shariahOnly,
  stockFilters,
  fundShariahMode,
  selectedCategories,
  selectedEntity,
  activeFundFilterCount,
  onClearStockShariah,
  onClearStockSector,
  onClearStockIndex,
  onClearFundShariah,
  onRemoveFundCategory,
  onClearFundEntity,
  onClearAllFundFilters,
}: MarketsActiveFilterChipsProps) {
  if (tab === 'stocks') {
    return (
      <div className="flex flex-wrap items-center gap-1.5">
        <AnimatePresence mode="popLayout">
          {shariahOnly && (
            <motion.button
              key="chip-stk-shariah"
              type="button"
              initial={{ opacity: 0, scale: 0.92 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0, scale: 0.92 }}
              transition={{ duration: 0.15 }}
              onClick={onClearStockShariah}
              className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
            >
              <span>متوافق شرعياً فقط</span>
              <X className="w-3.5 h-3.5" />
            </motion.button>
          )}
          {stockFilters.sector && (
            <motion.button
              key="chip-stk-sector"
              type="button"
              initial={{ opacity: 0, scale: 0.92 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0, scale: 0.92 }}
              transition={{ duration: 0.15 }}
              onClick={onClearStockSector}
              className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
            >
              <span>القطاع: {stockFilters.sector}</span>
              <X className="w-3.5 h-3.5" />
            </motion.button>
          )}
          {stockFilters.indexCode && (
            <motion.button
              key="chip-stk-index"
              type="button"
              initial={{ opacity: 0, scale: 0.92 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0, scale: 0.92 }}
              transition={{ duration: 0.15 }}
              onClick={onClearStockIndex}
              className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
            >
              <span>المؤشر: {stockFilters.indexCode}</span>
              <X className="w-3.5 h-3.5" />
            </motion.button>
          )}
        </AnimatePresence>
      </div>
    );
  }

  if (tab === 'funds') {
    const entityOpt = selectedEntity
      ? (selectedEntity.kind === 'bank' ? getBankFilterOptions() : getManagerFilterOptions())
          .find((item) => item.id === selectedEntity.id)
      : undefined;

    return (
      <div className="flex flex-wrap items-center gap-1.5">
        <AnimatePresence mode="popLayout">
          {fundShariahMode !== 'all' && (
            <motion.button
              key="chip-shariah"
              type="button"
              initial={{ opacity: 0, scale: 0.92 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0, scale: 0.92 }}
              transition={{ duration: 0.15 }}
              onClick={onClearFundShariah}
              className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
            >
              <span>{fundShariahMode === 'islamic' ? 'شرعي فقط' : 'تقليدي فقط'}</span>
              <X className="w-3.5 h-3.5" />
            </motion.button>
          )}

          {selectedCategories.map((catId) => (
            <motion.button
              key={`chip-cat-${catId}`}
              type="button"
              initial={{ opacity: 0, scale: 0.92 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0, scale: 0.92 }}
              transition={{ duration: 0.15 }}
              onClick={() => onRemoveFundCategory(catId)}
              className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
            >
              <span>{getFundCategoryLabel(catId)}</span>
              <X className="w-3.5 h-3.5" />
            </motion.button>
          ))}

          {selectedEntity && entityOpt && (
            <motion.button
              key={`chip-ent-${selectedEntity.kind}-${selectedEntity.id}`}
              type="button"
              initial={{ opacity: 0, scale: 0.92 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0, scale: 0.92 }}
              transition={{ duration: 0.15 }}
              onClick={onClearFundEntity}
              className="inline-flex items-center gap-1.5 px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] border border-[var(--accent)]/30 text-[12px] font-bold cursor-pointer hover:opacity-85 transition-opacity"
            >
              <EntityAvatar logoPath={entityOpt.logoPath} label={entityOpt.label} size={16} />
              <span>{entityOpt.label}</span>
              <X className="w-3.5 h-3.5" />
            </motion.button>
          )}

          {activeFundFilterCount > 0 && (
            <motion.button
              key="chip-clear-all"
              type="button"
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              transition={{ duration: 0.15 }}
              onClick={onClearAllFundFilters}
              className="text-[12px] font-bold text-[var(--ink-muted)] hover:text-[var(--bad)] px-2 py-1 cursor-pointer transition-colors"
            >
              مسح الكل
            </motion.button>
          )}
        </AnimatePresence>
      </div>
    );
  }

  return null;
}
