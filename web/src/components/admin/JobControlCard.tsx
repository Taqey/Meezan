'use client';

import React from 'react';
import { AlertTriangle, Play } from 'lucide-react';
import type { ScrapeJobLive } from './types';

export function JobControlCard({
  title,
  jobKey,
  enabled,
  statusText,
  isRunning,
  live,
  lastMeta,
  errorReason,
  busy,
  onToggle,
  onRun,
}: {
  title: string;
  jobKey: string;
  enabled: boolean;
  statusText: string;
  isRunning: boolean;
  live?: ScrapeJobLive | null;
  lastMeta: string;
  errorReason?: string | null;
  busy: boolean;
  onToggle: () => void;
  onRun: () => void;
}) {
  const pct =
    live?.percentComplete != null
      ? Math.min(100, Math.round(live.percentComplete))
      : live?.totalStocks && live.totalStocks > 0 && live.processedCount != null
        ? Math.min(100, Math.round((live.processedCount / live.totalStocks) * 100))
        : null;

  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-5 flex flex-col justify-between gap-3">
      <div>
        <div className="flex items-start justify-between gap-2 mb-2">
          <div>
            <h2 className="text-[14.5px] font-extrabold m-0">{title}</h2>
            <span className="num-ltr text-[11px] text-[var(--ink-muted)]">{jobKey}</span>
          </div>
          <button
            type="button"
            onClick={onToggle}
            disabled={busy}
            className={`px-3 py-1 rounded-full text-[11px] font-bold cursor-pointer transition-colors ${
              enabled
                ? 'bg-[var(--good-soft)] text-[var(--good)]'
                : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]'
            }`}
          >
            {enabled ? 'مفعّل' : 'متوقف'}
          </button>
        </div>

        <p className="text-[12px] text-[var(--ink-secondary)] m-0 mb-1.5">
          <strong>الحالة:</strong> {statusText}
        </p>
        <p className="text-[11.5px] text-[var(--ink-muted)] m-0">{lastMeta}</p>

        {errorReason && (
          <div className="mt-2 p-2 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[11.5px] flex items-start gap-1.5">
            <AlertTriangle className="w-3.5 h-3.5 shrink-0 mt-0.5" />
            <span className="break-words">{errorReason}</span>
          </div>
        )}

        {isRunning && (
          <div className="mt-3">
            <div className="flex justify-between items-center text-[11px] font-bold mb-1 gap-2">
              <span className="truncate">
                {live?.currentStockTicker
                  ? `جاري: ${live.currentStockTicker} (${live.processedCount ?? 0}/${live.totalStocks ?? '?'})`
                  : 'جاري بدء السحب وجلب الأسعار...'}
              </span>
              <span className="num-ltr shrink-0">
                {pct != null ? `${pct}%` : '…'}
                {live?.estimatedSecondsRemaining != null && live.estimatedSecondsRemaining > 0
                  ? ` · ~${Math.ceil(live.estimatedSecondsRemaining)}ث`
                  : ''}
              </span>
            </div>
            <div className="w-full h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
              <div
                className={`h-full bg-[var(--accent)] transition-all duration-300 ${pct == null ? 'animate-pulse w-1/3' : ''}`}
                style={pct != null ? { width: `${Math.max(4, pct)}%` } : undefined}
              />
            </div>
          </div>
        )}
      </div>

      <button
        type="button"
        disabled={busy || isRunning}
        onClick={onRun}
        className="w-full py-2 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] text-[12.5px] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer disabled:opacity-60"
      >
        <Play className="w-3.5 h-3.5" />
        <span>{isRunning ? 'يعمل الآن...' : 'تشغيل الآن'}</span>
      </button>
    </div>
  );
}
