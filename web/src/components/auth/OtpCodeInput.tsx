'use client';

import React, { useEffect, useRef } from 'react';
import { motion } from 'framer-motion';
import { SNAPPY_SPRING } from '@/components/motion/MeezanMotion';

export function OtpCodeInput({
  value,
  onChange,
  length = 6,
  disabled = false,
  error = false,
  verified = false,
  autoFocus = false,
  onComplete,
  ariaLabel = 'رمز التحقق المكون من 6 أرقام',
}: {
  value: string;
  onChange: (code: string) => void;
  length?: number;
  disabled?: boolean;
  error?: boolean;
  verified?: boolean;
  autoFocus?: boolean;
  onComplete?: (code: string) => void;
  ariaLabel?: string;
}) {
  const inputRefs = useRef<Array<HTMLInputElement | null>>([]);
  const digits = Array.from({ length }, (_, idx) => value[idx] ?? '');

  useEffect(() => {
    if (autoFocus && inputRefs.current[0] && !disabled) {
      inputRefs.current[0].focus();
    }
  }, [autoFocus, disabled]);

  const emitCode = (nextDigits: string[]) => {
    const joined = nextDigits.join('').slice(0, length);
    onChange(joined);
    if (joined.length === length && !nextDigits.includes('')) {
      onComplete?.(joined);
    }
  };

  const handleChange = (idx: number, raw: string) => {
    const cleaned = raw.replace(/\D/g, '');
    if (!cleaned) {
      const next = [...digits];
      next[idx] = '';
      emitCode(next);
      return;
    }

    // Handle multi-digit autofill / mobile keyboard paste into a single cell
    if (cleaned.length > 1) {
      const next = Array.from({ length }, (_, i) => cleaned[i] ?? '');
      emitCode(next);
      const focusIdx = Math.min(cleaned.length, length - 1);
      inputRefs.current[focusIdx]?.focus();
      return;
    }

    const next = [...digits];
    next[idx] = cleaned[0];
    emitCode(next);
    if (idx < length - 1) {
      inputRefs.current[idx + 1]?.focus();
    }
  };

  const handleKeyDown = (idx: number, e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Backspace') {
      if (digits[idx]) {
        const next = [...digits];
        next[idx] = '';
        emitCode(next);
      } else if (idx > 0) {
        const next = [...digits];
        next[idx - 1] = '';
        emitCode(next);
        inputRefs.current[idx - 1]?.focus();
      }
      e.preventDefault();
    } else if (e.key === 'ArrowLeft' && idx > 0) {
      inputRefs.current[idx - 1]?.focus();
      e.preventDefault();
    } else if (e.key === 'ArrowRight' && idx < length - 1) {
      inputRefs.current[idx + 1]?.focus();
      e.preventDefault();
    }
  };

  const handlePaste = (e: React.ClipboardEvent<HTMLInputElement>) => {
    const pasted = e.clipboardData.getData('text').replace(/\D/g, '').slice(0, length);
    if (!pasted) return;
    e.preventDefault();
    const next = Array.from({ length }, (_, i) => pasted[i] ?? '');
    emitCode(next);
    const focusIdx = Math.min(pasted.length - 1, length - 1);
    inputRefs.current[Math.max(0, focusIdx)]?.focus();
  };

  return (
    <motion.div
      dir="ltr"
      role="group"
      aria-label={ariaLabel}
      animate={
        error
          ? { x: [0, -8, 8, -5, 5, 0], transition: { duration: 0.36 } }
          : { x: 0 }
      }
      className="grid grid-cols-6 gap-2 sm:gap-2.5 w-full"
    >
      {digits.map((digit, idx) => {
        const filled = digit !== '';
        return (
          <motion.input
            key={idx}
            ref={(el) => {
              inputRefs.current[idx] = el;
            }}
            type="text"
            inputMode="numeric"
            pattern="[0-9]*"
            maxLength={length}
            autoComplete={idx === 0 ? 'one-time-code' : 'off'}
            disabled={disabled || verified}
            value={digit}
            aria-label={`رقم ${idx + 1} من ${length}`}
            onChange={(e) => handleChange(idx, e.target.value)}
            onKeyDown={(e) => handleKeyDown(idx, e)}
            onPaste={handlePaste}
            onFocus={(e) => e.currentTarget.select()}
            animate={
              verified
                ? { scale: [1, 1.08, 1], transition: { ...SNAPPY_SPRING, delay: idx * 0.04 } }
                : filled
                  ? { scale: [0.92, 1.06, 1], transition: SNAPPY_SPRING }
                  : { scale: 1 }
            }
            className={`num-ltr h-12 sm:h-14 w-full text-center text-xl sm:text-2xl font-extrabold rounded-2xl border transition-all focus:outline-none disabled:opacity-75 ${
              verified
                ? 'border-[var(--good)] bg-[var(--good-soft)] text-[var(--good)] shadow-[0_0_16px_rgba(16,185,129,0.22)]'
                : error
                  ? 'border-[var(--bad)] bg-[var(--bad-soft)]/50 text-[var(--bad)]'
                  : filled
                    ? 'border-[var(--accent)] bg-[var(--accent-soft)]/50 text-[var(--ink)] shadow-[0_4px_12px_rgba(13,122,95,0.12)]'
                    : 'border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] focus:border-[var(--accent)] focus:ring-2 focus:ring-[var(--accent)]/20'
            }`}
          />
        );
      })}
    </motion.div>
  );
}
