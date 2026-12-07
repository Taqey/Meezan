'use client';

import React, { useState } from 'react';
import { Keyboard, Minus, Plus } from 'lucide-react';

export interface NumberPreset {
  label: string;
  value: number;
  sublabel?: string;
}

export interface SmartNumberPickerProps {
  label?: string;
  value: number;
  onChange: (n: number) => void;
  presets: ReadonlyArray<NumberPreset>;
  min: number;
  max: number;
  step: number;
  unit: string;
  variant?: 'wizard' | 'compact';
}

export function SmartNumberPicker({
  label,
  value,
  onChange,
  presets,
  min,
  max,
  step,
  unit,
  variant = 'compact',
}: SmartNumberPickerProps) {
  const [manualOpen, setManualOpen] = useState(false);

  const isWizard = variant === 'wizard';
  const clampedRangeValue = Math.min(max, Math.max(min, value));

  const adjustByStep = (delta: number) => {
    const next = Math.max(0, Number((value + delta).toFixed(2)));
    onChange(next);
  };

  return (
    <div
      className={
        isWizard
          ? 'flex flex-col gap-5 min-w-0'
          : 'rounded-2xl border border-[var(--border)] bg-[var(--bg)] p-3 flex flex-col gap-2.5 min-w-0'
      }
    >
      {/* Header + Value Display + Quick Stepper (+ Compact Manual Toggle) */}
      <div className="flex flex-wrap items-center justify-between gap-2 min-w-0">
        {label ? (
          <span
            className={
              isWizard
                ? 'text-[13.5px] font-bold text-[var(--ink-secondary)]'
                : 'text-[12.5px] font-bold text-[var(--ink-secondary)] min-w-0'
            }
          >
            {label}
          </span>
        ) : (
          <span className="text-[12px] font-bold text-[var(--ink-muted)]">القيمة المختارة</span>
        )}

        <div className="flex items-center gap-1.5 min-w-0">
          {!isWizard && (
            <button
              type="button"
              onClick={() => setManualOpen((prev) => !prev)}
              aria-label="تعديل يدوياً"
              title="تعديل يدوياً"
              className={`w-7 h-7 rounded-full border grid place-items-center transition-colors cursor-pointer shrink-0 ${
                manualOpen
                  ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                  : 'border-[var(--border-strong)] bg-[var(--surface)] text-[var(--ink-muted)] hover:text-[var(--accent)]'
              }`}
            >
              <Keyboard className="w-3.5 h-3.5" />
            </button>
          )}

          <button
            type="button"
            onClick={() => adjustByStep(-step)}
            aria-label={`إنقاص بمقدار ${step}`}
            className="w-7 h-7 sm:w-8 sm:h-8 rounded-full border border-[var(--border-strong)] bg-[var(--surface)] text-[var(--ink)] grid place-items-center hover:border-[var(--accent)] hover:text-[var(--accent)] transition-colors cursor-pointer shrink-0"
          >
            <Minus className="w-3.5 h-3.5" />
          </button>

          <div
            className={`num-ltr rounded-xl border border-[var(--border)] bg-[var(--surface)] font-extrabold text-[var(--ink)] flex items-baseline gap-1 min-w-0 ${
              isWizard ? 'text-xl sm:text-2xl px-4 py-1.5' : 'text-[14px] px-2.5 py-1'
            }`}
          >
            <span>{value.toLocaleString('en-US')}</span>
            <span className="text-[11px] font-bold text-[var(--ink-muted)] whitespace-nowrap">{unit}</span>
          </div>

          <button
            type="button"
            onClick={() => adjustByStep(step)}
            aria-label={`زيادة بمقدار ${step}`}
            className="w-7 h-7 sm:w-8 sm:h-8 rounded-full border border-[var(--border-strong)] bg-[var(--surface)] text-[var(--ink)] grid place-items-center hover:border-[var(--accent)] hover:text-[var(--accent)] transition-colors cursor-pointer shrink-0"
          >
            <Plus className="w-3.5 h-3.5" />
          </button>
        </div>
      </div>

      {/* Inline Manual Input (when toggled in compact mode) */}
      {!isWizard && manualOpen && (
        <div className="flex items-center justify-between gap-2 pt-0.5 min-w-0">
          <span className="text-[11.5px] font-semibold text-[var(--ink-muted)]">إدخال دقيق:</span>
          <input
            type="number"
            min={0}
            step="any"
            value={value}
            onChange={(e) => onChange(Math.max(0, Number(e.target.value || 0)))}
            className="num-ltr w-36 max-w-full px-3 py-1 rounded-xl border border-[var(--border-strong)] bg-[var(--surface)] text-[var(--ink)] text-[13px] font-bold"
          />
        </div>
      )}

      {/* 1-Tap Presets */}
      <div
        className={
          isWizard
            ? 'grid grid-cols-2 sm:grid-cols-3 gap-2.5 min-w-0'
            : 'flex flex-wrap gap-1.5 min-w-0'
        }
      >
        {presets.map((preset) => {
          const active = Math.abs(value - preset.value) < 0.001;
          return (
            <button
              key={`${preset.label}-${preset.value}`}
              type="button"
              onClick={() => onChange(preset.value)}
              className={
                isWizard
                  ? `p-3.5 rounded-2xl border text-center transition-colors cursor-pointer min-w-0 ${
                      active
                        ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                        : 'border-[var(--border)] bg-[var(--bg)] text-[var(--ink)] hover:border-[var(--border-strong)]'
                    }`
                  : `px-2.5 py-1.5 rounded-xl border text-[12px] font-bold transition-colors cursor-pointer ${
                      active
                        ? 'border-[var(--accent)] bg-[var(--accent-soft)] text-[var(--accent)]'
                        : 'border-[var(--border)] bg-[var(--surface)] text-[var(--ink-secondary)] hover:border-[var(--border-strong)]'
                    }`
              }
            >
              <span className={isWizard ? 'block text-[14px] font-extrabold' : 'num-ltr'}>
                {preset.label}
              </span>
              {preset.sublabel && isWizard && (
                <span className="block text-[11.5px] text-[var(--ink-muted)] mt-0.5">
                  {preset.sublabel}
                </span>
              )}
            </button>
          );
        })}
      </div>

      {/* Smooth Range Slider */}
      <div className="flex flex-col gap-1 min-w-0">
        <input
          type="range"
          min={min}
          max={max}
          step={step}
          value={clampedRangeValue}
          onChange={(e) => onChange(Number(e.target.value))}
          aria-label={label ?? 'اختيار القيمة'}
          className="w-full accent-[var(--accent)] cursor-pointer"
        />
        <div className="flex justify-between text-[11px] text-[var(--ink-muted)] num-ltr">
          <span>
            {min.toLocaleString('en-US')} {unit}
          </span>
          <span>
            {max.toLocaleString('en-US')} {unit}
          </span>
        </div>
      </div>

      {/* Optional Manual Input Toggle (wizard mode only — compact toggle lives in header) */}
      {isWizard && (
        <div className="flex flex-wrap items-center justify-between gap-2 min-w-0">
          <button
            type="button"
            onClick={() => setManualOpen((prev) => !prev)}
            className="inline-flex items-center gap-1.5 text-[12px] font-bold text-[var(--ink-secondary)] hover:text-[var(--accent)] transition-colors cursor-pointer bg-transparent border-0 p-0"
          >
            <Keyboard className="w-3.5 h-3.5" />
            <span>إدخال رقم محدد</span>
          </button>

          {manualOpen && (
            <input
              type="number"
              min={0}
              step="any"
              value={value}
              onChange={(e) => onChange(Math.max(0, Number(e.target.value || 0)))}
              className="num-ltr w-36 max-w-full px-3 py-1.5 rounded-xl border border-[var(--border-strong)] bg-[var(--surface)] text-[var(--ink)] text-[13.5px] font-bold"
            />
          )}
        </div>
      )}
    </div>
  );
}
