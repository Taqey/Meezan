'use client';

import React, { useMemo, useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { ChevronLeft } from 'lucide-react';
import {
  computeTreemapLayout,
  getHeatmapStyle,
  type TreemapItem,
} from '@/lib/treemap';

export interface TreemapBreadcrumb {
  label: string;
  onClick?: () => void;
}

interface MarketTreemapProps<T = unknown> {
  items: TreemapItem<T>[];
  loading?: boolean;
  emptyMessage?: string;
  title?: string;
  subtitle?: string;
  breadcrumbs?: TreemapBreadcrumb[];
  onSelectItem?: (item: TreemapItem<T>) => void;
  headerAction?: React.ReactNode;
  heightClass?: string;
  layoutKey?: string;
}

const SKELETON_BLOCKS = [
  { x: 0, y: 0, w: 42, h: 58 },
  { x: 42, y: 0, w: 32, h: 58 },
  { x: 74, y: 0, w: 26, h: 36 },
  { x: 74, y: 36, w: 26, h: 22 },
  { x: 0, y: 58, w: 28, h: 42 },
  { x: 28, y: 58, w: 26, h: 42 },
  { x: 54, y: 58, w: 24, h: 42 },
  { x: 78, y: 58, w: 22, h: 42 },
];

function formatChangePct(val: number | null | undefined): string {
  if (val == null || !Number.isFinite(val)) return '—';
  const sign = val > 0 ? '+' : '';
  return `${sign}${val.toFixed(2)}%`;
}

export function MarketTreemap<T = unknown>({
  items,
  loading = false,
  emptyMessage = 'لا توجد بيانات لعرضها في الخريطة الحرارية.',
  title,
  subtitle,
  breadcrumbs,
  onSelectItem,
  headerAction,
  heightClass = 'h-[420px] sm:h-[500px]',
  layoutKey,
}: MarketTreemapProps<T>) {
  const [hoveredItem, setHoveredItem] = useState<TreemapItem<T> | null>(null);

  const rects = useMemo(() => computeTreemapLayout(items), [items]);
  const computedKey =
    layoutKey ??
    `${items.length}-${items
      .slice(0, 5)
      .map((i) => i.id)
      .join(',')}`;

  return (
    <div className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-3 sm:p-4 flex flex-col gap-3">
      {/* Header / Breadcrumbs / Legend */}
      {(breadcrumbs?.length || title || subtitle || headerAction) && (
        <div className="flex flex-wrap items-center justify-between gap-2.5 pb-2 border-b border-[var(--border)]">
          <div className="flex flex-col gap-1 min-w-0">
            {breadcrumbs && breadcrumbs.length > 0 && (
              <nav
                aria-label="مسار الخريطة"
                className="flex flex-wrap items-center gap-1 text-[12px] font-bold"
              >
                {breadcrumbs.map((bc, i) => {
                  const isLast = i === breadcrumbs.length - 1;
                  return (
                    <React.Fragment key={`${bc.label}-${i}`}>
                      {i > 0 && (
                        <ChevronLeft className="w-3.5 h-3.5 text-[var(--ink-muted)] shrink-0" />
                      )}
                      {bc.onClick && !isLast ? (
                        <button
                          type="button"
                          onClick={bc.onClick}
                          className="text-[var(--accent)] hover:underline cursor-pointer bg-transparent border-0 p-0 font-bold"
                        >
                          {bc.label}
                        </button>
                      ) : (
                        <span className="text-[var(--ink)]">{bc.label}</span>
                      )}
                    </React.Fragment>
                  );
                })}
              </nav>
            )}
            {title && (
              <h2 className="text-[15px] sm:text-[16px] font-extrabold text-[var(--ink)] m-0">
                {title}
              </h2>
            )}
            {subtitle && (
              <p className="text-[12px] text-[var(--ink-muted)] m-0">{subtitle}</p>
            )}
          </div>

          <div className="flex flex-wrap items-center gap-2">
            {/* Heatmap color legend */}
            <div className="hidden md:inline-flex items-center gap-1.5 px-2.5 py-1 rounded-xl bg-[var(--bg)] border border-[var(--border)] text-[11px] font-bold text-[var(--ink-muted)] num-ltr">
              <span className="inline-flex items-center gap-1">
                <span className="w-2.5 h-2.5 rounded-sm" style={{ backgroundColor: '#991b1b' }} />
                -3%
              </span>
              <span className="inline-flex items-center gap-1">
                <span className="w-2.5 h-2.5 rounded-sm" style={{ backgroundColor: '#dc2626' }} />
                -1%
              </span>
              <span className="inline-flex items-center gap-1">
                <span className="w-2.5 h-2.5 rounded-sm" style={{ backgroundColor: '#334155' }} />
                0%
              </span>
              <span className="inline-flex items-center gap-1">
                <span className="w-2.5 h-2.5 rounded-sm" style={{ backgroundColor: '#059669' }} />
                +1%
              </span>
              <span className="inline-flex items-center gap-1">
                <span className="w-2.5 h-2.5 rounded-sm" style={{ backgroundColor: '#047857' }} />
                +3%
              </span>
            </div>
            {headerAction}
          </div>
        </div>
      )}

      {/* Treemap Canvas */}
      <div
        dir="ltr"
        className={`relative w-full ${heightClass} rounded-xl overflow-hidden bg-[var(--bg)] border border-[var(--border)]`}
      >
        {loading ? (
          <div className="absolute inset-0 p-1">
            {SKELETON_BLOCKS.map((blk, i) => (
              <motion.div
                key={`tmsk-${i}`}
                initial={{ opacity: 0, y: 10, scale: 0.97 }}
                animate={{ opacity: 1, y: 0, scale: 1 }}
                transition={{
                  duration: 0.28,
                  delay: i * 0.035,
                  ease: [0.16, 1, 0.3, 1],
                }}
                style={{
                  left: `${blk.x}%`,
                  top: `${blk.y}%`,
                  width: `${blk.w}%`,
                  height: `${blk.h}%`,
                }}
                className="absolute p-[2px]"
              >
                <div className="w-full h-full rounded-lg bg-[var(--surface-subtle)] animate-pulse border border-[var(--border)] flex flex-col items-center justify-center gap-1.5 p-2">
                  <div className="h-3 w-1/2 max-w-[90px] rounded bg-[var(--border)]" />
                  <div className="h-2.5 w-1/3 max-w-[56px] rounded bg-[var(--border)]/70" />
                </div>
              </motion.div>
            ))}
          </div>
        ) : rects.length === 0 ? (
          <div
            dir="rtl"
            className="w-full h-full grid place-items-center text-[13.5px] text-[var(--ink-muted)] px-4 text-center"
          >
            {emptyMessage}
          </div>
        ) : (
          <motion.div
            key={computedKey}
            initial={{ opacity: 0, y: 12, scale: 0.99 }}
            animate={{ opacity: 1, y: 0, scale: 1 }}
            transition={{ duration: 0.3, ease: [0.16, 1, 0.3, 1] }}
            className="relative w-full h-full"
          >
            {rects.map((rect, idx) => {
              const { item, x, y, w, h } = rect;
              const hm = getHeatmapStyle(item.changePct);
              const isXL = w >= 16 && h >= 24;
              const isLarge = !isXL && w >= 12 && h >= 17;
              const isMedium = !isXL && !isLarge && w >= 7.5 && h >= 11;
              const isSmall = !isXL && !isLarge && !isMedium && w >= 4.2 && h >= 6.5;

              const tileContent = (
                <div
                  dir="rtl"
                  style={{
                    backgroundColor: hm.bg,
                    borderColor: hm.border,
                    color: hm.text,
                  }}
                  className="w-full h-full rounded-lg border px-1.5 py-1 sm:px-2 sm:py-1.5 flex flex-col items-center justify-center text-center overflow-hidden select-none transition-all duration-150 group-hover:brightness-110 group-hover:ring-2 group-hover:ring-white/85"
                >
                  {isXL && (
                    <>
                      <span className="text-[13px] sm:text-[14px] font-extrabold leading-[1.35] line-clamp-2 max-w-full">
                        {item.label}
                      </span>
                      {item.sublabel && (
                        <span className="text-[11px] leading-[1.3] opacity-85 mt-0.5 truncate max-w-full shrink-0">
                          {item.sublabel}
                        </span>
                      )}
                      {item.changePct != null && (
                        <span className="num-ltr text-[12px] sm:text-[13px] leading-[1.25] font-extrabold mt-1 px-1.5 py-0.5 rounded bg-black/20 shrink-0">
                          {formatChangePct(item.changePct)}
                        </span>
                      )}
                      {item.badge && h >= 28 && (
                        <span className="text-[10.5px] leading-[1.3] opacity-85 mt-1 truncate max-w-full shrink-0">
                          {item.badge}
                        </span>
                      )}
                    </>
                  )}
                  {isLarge && (
                    <>
                      <span
                        className={`text-[12px] sm:text-[13px] font-extrabold max-w-full ${
                          h >= 22 ? 'leading-[1.35] line-clamp-2' : 'leading-[1.4] truncate'
                        }`}
                      >
                        {item.label}
                      </span>
                      {item.sublabel && h >= 20 && (
                        <span className="text-[10.5px] leading-[1.25] opacity-85 mt-0.5 truncate max-w-full shrink-0">
                          {item.sublabel}
                        </span>
                      )}
                      {item.changePct != null && (
                        <span className="num-ltr text-[11px] sm:text-[12px] leading-[1.25] font-extrabold mt-0.5 px-1.5 py-0.5 rounded bg-black/20 shrink-0">
                          {formatChangePct(item.changePct)}
                        </span>
                      )}
                    </>
                  )}
                  {isMedium && (
                    <>
                      <span className="text-[11px] sm:text-[11.5px] font-bold leading-[1.4] truncate max-w-full">
                        {item.label}
                      </span>
                      {item.changePct != null && (
                        <span className="num-ltr text-[10.5px] leading-[1.25] font-bold opacity-95 mt-0.5 shrink-0">
                          {formatChangePct(item.changePct)}
                        </span>
                      )}
                      {item.changePct == null && item.badge && h >= 15 && (
                        <span className="text-[10px] leading-[1.25] opacity-85 mt-0.5 truncate max-w-full shrink-0">
                          {item.badge}
                        </span>
                      )}
                    </>
                  )}
                  {isSmall && (
                    <>
                      <span className="text-[9.5px] sm:text-[10.5px] font-bold leading-[1.35] truncate max-w-full">
                        {item.sublabel || item.label}
                      </span>
                      {item.changePct != null && h >= 9.5 && (
                        <span className="num-ltr text-[9px] leading-[1.2] font-bold opacity-90 mt-0.5 shrink-0">
                          {formatChangePct(item.changePct)}
                        </span>
                      )}
                    </>
                  )}
                </div>
              );

              const wrapperStyle: React.CSSProperties = {
                left: `${x}%`,
                top: `${y}%`,
                width: `${w}%`,
                height: `${h}%`,
                padding: '2px',
              };

              const tooltipText = `${item.label}${item.sublabel ? ` (${item.sublabel})` : ''} • ${formatChangePct(item.changePct)}${item.badge ? ` • ${item.badge}` : ''}`;

              if (onSelectItem) {
                return (
                  <motion.button
                    key={item.id}
                    type="button"
                    initial={{ opacity: 0, scale: 0.96 }}
                    animate={{ opacity: 1, scale: 1 }}
                    transition={{
                      duration: 0.24,
                      delay: Math.min(idx * 0.012, 0.22),
                      ease: [0.16, 1, 0.3, 1],
                    }}
                    style={wrapperStyle}
                    title={tooltipText}
                    onMouseEnter={() => setHoveredItem(item)}
                    onMouseLeave={() => setHoveredItem(null)}
                    onFocus={() => setHoveredItem(item)}
                    onClick={() => onSelectItem(item)}
                    className="group absolute border-0 bg-transparent cursor-pointer hover:z-20 focus:z-20 outline-none"
                  >
                    {tileContent}
                  </motion.button>
                );
              }

              if (item.href) {
                return (
                  <motion.div
                    key={item.id}
                    initial={{ opacity: 0, scale: 0.96 }}
                    animate={{ opacity: 1, scale: 1 }}
                    transition={{
                      duration: 0.24,
                      delay: Math.min(idx * 0.012, 0.22),
                      ease: [0.16, 1, 0.3, 1],
                    }}
                    style={wrapperStyle}
                    className="group absolute hover:z-20"
                    onMouseEnter={() => setHoveredItem(item)}
                    onMouseLeave={() => setHoveredItem(null)}
                  >
                    <Link
                      href={item.href}
                      title={tooltipText}
                      className="block w-full h-full no-underline"
                    >
                      {tileContent}
                    </Link>
                  </motion.div>
                );
              }

              return (
                <motion.div
                  key={item.id}
                  initial={{ opacity: 0, scale: 0.96 }}
                  animate={{ opacity: 1, scale: 1 }}
                  transition={{
                    duration: 0.24,
                    delay: Math.min(idx * 0.012, 0.22),
                    ease: [0.16, 1, 0.3, 1],
                  }}
                  style={wrapperStyle}
                  title={tooltipText}
                  onMouseEnter={() => setHoveredItem(item)}
                  onMouseLeave={() => setHoveredItem(null)}
                  className="group absolute hover:z-20"
                >
                  {tileContent}
                </motion.div>
              );
            })}
          </motion.div>
        )}
      </div>

      {/* Bottom Hover Status Strip */}
      <div className="min-h-[26px] flex flex-wrap items-center justify-between gap-2 text-[12px] text-[var(--ink-secondary)] px-1">
        {hoveredItem ? (
          <>
            <span className="font-bold text-[var(--ink)]">
              {hoveredItem.label}
              {hoveredItem.sublabel ? ` (${hoveredItem.sublabel})` : ''}
              {hoveredItem.badge ? ` — ${hoveredItem.badge}` : ''}
            </span>
            <span
              className={`num-ltr font-extrabold ${
                (hoveredItem.changePct ?? 0) > 0
                  ? 'text-[var(--good)]'
                  : (hoveredItem.changePct ?? 0) < 0
                  ? 'text-[var(--bad)]'
                  : 'text-[var(--ink-muted)]'
              }`}
            >
              {formatChangePct(hoveredItem.changePct)}
            </span>
          </>
        ) : (
          <span className="text-[var(--ink-muted)]">
            {onSelectItem
              ? 'مرّر المؤشر على أي مربع لعرض التفاصيل، أو اضغط عليه لفتح الخريطة التفصيلية.'
              : 'مرّر المؤشر على أي سهم لعرض التفاصيل، أو اضغط لفتح صفحة السهم.'}
          </span>
        )}
      </div>
    </div>
  );
}
