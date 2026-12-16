'use client';

import React, { useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { Check } from 'lucide-react';
import { PlusMinusIcon } from '@/components/AnimatedIcons';
import type { FundCategoryNodeId, FundCategoryTreeNode } from '@/lib/fund-display';

function hasSelectedDescendant(node: FundCategoryTreeNode, selected: FundCategoryNodeId[]): boolean {
  return node.children.some(
    (c) => selected.includes(c.id) || hasSelectedDescendant(c, selected)
  );
}

interface CategoryTreeNodeRowProps {
  node: FundCategoryTreeNode;
  depth: number;
  selectedCategories: FundCategoryNodeId[];
  expandedNodes: Set<FundCategoryNodeId>;
  onToggleExpand: (id: FundCategoryNodeId) => void;
  onToggleSelect: (id: FundCategoryNodeId) => void;
}

export function CategoryTreeNodeRow({
  node,
  depth,
  selectedCategories,
  expandedNodes,
  onToggleExpand,
  onToggleSelect,
}: CategoryTreeNodeRowProps) {
  const isSelected = selectedCategories.includes(node.id);
  const hasChildren = node.children.length > 0;
  const isExpanded = expandedNodes.has(node.id);
  const childActive = hasChildren && hasSelectedDescendant(node, selectedCategories);

  return (
    <div className="flex flex-col gap-1">
      <div
        className={`relative overflow-hidden w-full flex items-center justify-between gap-2 px-2.5 py-1.5 rounded-xl border text-[12.5px] font-bold transition-colors ${
          isSelected
            ? 'border-[var(--accent)] text-[var(--accent)] bg-[var(--bg)]'
            : 'border-[var(--border)] text-[var(--ink)] bg-[var(--bg)] hover:border-[var(--border-strong)]'
        }`}
      >
        <motion.span
          initial={{ width: 0 }}
          animate={{ width: `${node.pct}%` }}
          transition={{ duration: 0.32, ease: [0.16, 1, 0.3, 1] }}
          className={`absolute inset-y-0 start-0 pointer-events-none ${
            isSelected ? 'bg-[var(--accent-soft)]/70' : 'bg-[var(--surface-subtle)]/75'
          }`}
        />

        {/* Selection area */}
        <button
          type="button"
          onClick={() => onToggleSelect(node.id)}
          className="relative z-10 flex items-center gap-2 min-w-0 flex-1 text-start py-0.5 cursor-pointer"
        >
          <span
            className={`w-4 h-4 rounded-[5px] border grid place-items-center shrink-0 transition-colors ${
              isSelected
                ? 'bg-[var(--accent)] border-[var(--accent)] text-[var(--accent-fg)]'
                : 'border-[var(--border-strong)] bg-[var(--surface)]'
            }`}
          >
            {isSelected && <Check className="w-3 h-3" />}
          </span>
          <span className="truncate">{node.label}</span>
          {childActive && !isExpanded && (
            <span
              title="يوجد تصنيف فرعي محدد"
              className="w-1.5 h-1.5 rounded-full bg-[var(--accent)] shrink-0"
            />
          )}
        </button>

        {/* Count + Expand (+/-) control */}
        <div className="relative z-10 flex items-center gap-1.5 shrink-0">
          <span className="px-2 py-0.5 rounded-full text-[11px] num-ltr bg-[var(--surface)] text-[var(--ink-muted)] border border-[var(--border)]">
            {node.count}
          </span>
          {hasChildren && (
            <button
              type="button"
              aria-label={isExpanded ? `طي ${node.label}` : `فتح ${node.label}`}
              aria-expanded={isExpanded}
              onClick={(e) => {
                e.stopPropagation();
                onToggleExpand(node.id);
              }}
              className={`w-6 h-6 rounded-lg grid place-items-center cursor-pointer transition-colors ${
                isExpanded
                  ? 'bg-[var(--accent)] text-[var(--accent-fg)]'
                  : 'bg-[var(--surface-subtle)] text-[var(--ink-secondary)] hover:bg-[var(--accent-soft)] hover:text-[var(--accent)]'
              }`}
            >
              <PlusMinusIcon expanded={isExpanded} />
            </button>
          )}
        </div>
      </div>

      <AnimatePresence initial={false}>
        {hasChildren && isExpanded && (
          <motion.div
            initial={{ height: 0, opacity: 0 }}
            animate={{ height: 'auto', opacity: 1 }}
            exit={{ height: 0, opacity: 0 }}
            transition={{ duration: 0.18, ease: [0.16, 1, 0.3, 1] }}
            className="overflow-hidden"
          >
            <div className="flex flex-col gap-1 ps-3 ms-2.5 border-s border-[var(--border)] py-0.5">
              {node.children.map((child) => (
                <CategoryTreeNodeRow
                  key={child.id}
                  node={child}
                  depth={depth + 1}
                  selectedCategories={selectedCategories}
                  expandedNodes={expandedNodes}
                  onToggleExpand={onToggleExpand}
                  onToggleSelect={onToggleSelect}
                />
              ))}
            </div>
          </motion.div>
        )}
      </AnimatePresence>
    </div>
  );
}
