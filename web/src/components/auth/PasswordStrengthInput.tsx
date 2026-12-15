'use client';

import React, { useMemo, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { CheckCircle2, Eye, EyeOff, Lock } from 'lucide-react';
import { SNAPPY_SPRING } from '@/components/motion/MeezanMotion';

export interface PasswordStrengthInfo {
  score: 0 | 1 | 2 | 3;
  label: string;
  hint: string;
  color: string;
  widthPct: string;
}

export function evaluatePasswordStrength(pw: string): PasswordStrengthInfo {
  if (!pw) {
    return {
      score: 0,
      label: '',
      hint: '8 أحرف على الأقل تشمل حروفاً إنجليزية وأرقاماً',
      color: 'var(--border-strong)',
      widthPct: '0%',
    };
  }
  const hasLen = pw.length >= 8;
  const hasLower = /[a-z]/.test(pw);
  const hasDigit = /\d/.test(pw);
  const hasBonus = pw.length >= 12 || /[A-Z]/.test(pw) || /[^a-zA-Z0-9]/.test(pw);

  if (!hasLen || !hasLower || !hasDigit) {
    return {
      score: 1,
      label: 'ضعيفة',
      hint: !hasLen
        ? 'أضف حروفاً لتصل إلى 8 على الأقل'
        : !hasDigit
          ? 'أضف رقماً واحداً على الأقل'
          : 'أضف حرفاً إنجليزياً صغيراً (a-z)',
      color: 'var(--bad)',
      widthPct: '34%',
    };
  }

  if (!hasBonus) {
    return {
      score: 2,
      label: 'متوسطة',
      hint: 'جيدة — يمكنك تقويتها بحرف كبير أو رمز خاص',
      color: 'var(--warn)',
      widthPct: '68%',
    };
  }

  return {
    score: 3,
    label: 'قوية',
    hint: 'كلمة مرور قوية ومحمية',
    color: 'var(--good)',
    widthPct: '100%',
  };
}

export function PasswordStrengthInput({
  id,
  label = 'كلمة المرور',
  value,
  onChange,
  placeholder = '••••••••',
  showStrength = true,
  verified = false,
  required = true,
  minLength = 8,
  autoComplete = 'current-password',
}: {
  id: string;
  label?: string;
  value: string;
  onChange: (val: string) => void;
  placeholder?: string;
  showStrength?: boolean;
  verified?: boolean;
  required?: boolean;
  minLength?: number;
  autoComplete?: string;
}) {
  const [visible, setVisible] = useState(false);
  const strength = useMemo(() => evaluatePasswordStrength(value), [value]);

  return (
    <div>
      <div className="flex items-center justify-between gap-2 mb-1.5">
        <label htmlFor={id} className="text-[13px] font-bold flex items-center gap-1.5">
          <Lock className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
          <span>{label}</span>
        </label>
        {showStrength && strength.label && (
          <motion.span
            key={strength.label}
            initial={{ opacity: 0, scale: 0.9 }}
            animate={{ opacity: 1, scale: 1 }}
            className="text-[11.5px] font-bold px-2 py-0.5 rounded-full"
            style={{
              color: strength.color,
              backgroundColor: 'var(--surface-subtle)',
            }}
          >
            {strength.label}
          </motion.span>
        )}
      </div>

      <div className="relative">
        <AnimatePresence mode="wait">
          {verified ? (
            <motion.div
              key="verified-pill"
              initial={{ opacity: 0, scale: 0.92 }}
              animate={{ opacity: 1, scale: 1 }}
              transition={SNAPPY_SPRING}
              className="w-full h-[46px] rounded-xl border border-[var(--good)]/50 bg-[var(--good-soft)] flex items-center justify-center gap-2 text-[var(--good)] font-bold text-[13.5px]"
            >
              <CheckCircle2 className="w-4 h-4" />
              <span>تم التحقق من كلمة المرور</span>
            </motion.div>
          ) : (
            <motion.div key="input-box" className="relative">
              <input
                id={id}
                type={visible ? 'text' : 'password'}
                required={required}
                minLength={minLength}
                autoComplete={autoComplete}
                value={value}
                onChange={(e) => onChange(e.target.value)}
                placeholder={placeholder}
                className="num-ltr w-full pl-11 pr-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14px] focus:outline-none focus:border-[var(--accent)] transition-colors"
              />
              <button
                type="button"
                onClick={() => setVisible((v) => !v)}
                aria-label={visible ? 'إخفاء كلمة المرور' : 'إظهار كلمة المرور'}
                className="absolute left-2.5 top-1/2 -translate-y-1/2 w-8 h-8 rounded-lg inline-flex items-center justify-center text-[var(--ink-muted)] hover:text-[var(--ink)] hover:bg-[var(--surface-subtle)] cursor-pointer transition-colors"
              >
                {visible ? <EyeOff className="w-4 h-4" /> : <Eye className="w-4 h-4" />}
              </button>
            </motion.div>
          )}
        </AnimatePresence>
      </div>

      {showStrength && !verified && (
        <div className="mt-2">
          <div className="h-1.5 w-full rounded-full bg-[var(--surface-subtle)] overflow-hidden">
            <motion.div
              className="h-full rounded-full"
              initial={false}
              animate={{
                width: strength.widthPct,
                backgroundColor: strength.color,
              }}
              transition={{ duration: 0.28, ease: 'easeOut' }}
            />
          </div>
          <p className="mt-1 text-[11.5px] text-[var(--ink-muted)] m-0">{strength.hint}</p>
        </div>
      )}
    </div>
  );
}
