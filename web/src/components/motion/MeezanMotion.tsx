'use client';

import React from 'react';
import { AnimatePresence, motion, type Transition } from 'framer-motion';
import { Check, Loader2 } from 'lucide-react';

export const MEEZAN_SPRING: Transition = {
  type: 'spring',
  stiffness: 380,
  damping: 30,
  mass: 0.85,
};

export const SNAPPY_SPRING: Transition = {
  type: 'spring',
  stiffness: 460,
  damping: 32,
};

export const GENTLE_SPRING: Transition = {
  type: 'spring',
  stiffness: 260,
  damping: 26,
};

export function PageTransition({
  children,
  className = '',
}: {
  children: React.ReactNode;
  className?: string;
}) {
  return (
    <motion.div
      initial={{ opacity: 0, y: 10 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.28, ease: [0.22, 1, 0.36, 1] }}
      className={className}
    >
      {children}
    </motion.div>
  );
}

export function SpringCard({
  children,
  className = '',
  hoverLift = true,
}: {
  children: React.ReactNode;
  className?: string;
  hoverLift?: boolean;
}) {
  return (
    <motion.div
      whileHover={hoverLift ? { y: -3, transition: SNAPPY_SPRING } : undefined}
      whileTap={{ scale: 0.99, transition: SNAPPY_SPRING }}
      className={className}
    >
      {children}
    </motion.div>
  );
}

export function StaggerGroup({
  children,
  className = '',
}: {
  children: React.ReactNode;
  className?: string;
}) {
  return (
    <motion.div
      initial="hidden"
      animate="visible"
      variants={{
        hidden: {},
        visible: {
          transition: { staggerChildren: 0.055, delayChildren: 0.04 },
        },
      }}
      className={className}
    >
      {children}
    </motion.div>
  );
}

export function StaggerItem({
  children,
  className = '',
}: {
  children: React.ReactNode;
  className?: string;
}) {
  return (
    <motion.div
      variants={{
        hidden: { opacity: 0, y: 10 },
        visible: { opacity: 1, y: 0, transition: MEEZAN_SPRING },
      }}
      className={className}
    >
      {children}
    </motion.div>
  );
}

export type MorphButtonState = 'idle' | 'loading' | 'success' | 'error';

export function MorphActionButton({
  state,
  idleLabel,
  loadingLabel = 'جاري التنفيذ...',
  successLabel = 'تم بنجاح',
  icon,
  disabled = false,
  type = 'submit',
  onClick,
  className = '',
}: {
  state: MorphButtonState;
  idleLabel: string;
  loadingLabel?: string;
  successLabel?: string;
  icon?: React.ReactNode;
  disabled?: boolean;
  type?: 'submit' | 'button';
  onClick?: () => void;
  className?: string;
}) {
  const isSuccess = state === 'success';
  const isLoading = state === 'loading';
  const isError = state === 'error';

  return (
    <motion.button
      type={type}
      onClick={onClick}
      disabled={disabled || isLoading || isSuccess}
      animate={
        isError
          ? { x: [0, -7, 7, -5, 5, 0], transition: { duration: 0.36 } }
          : isSuccess
            ? { scale: [1, 1.03, 1], transition: SNAPPY_SPRING }
            : { x: 0, scale: 1 }
      }
      whileHover={!disabled && state === 'idle' ? { scale: 1.015, transition: SNAPPY_SPRING } : undefined}
      whileTap={!disabled && state === 'idle' ? { scale: 0.975, transition: SNAPPY_SPRING } : undefined}
      className={`relative w-full py-3.5 px-5 rounded-full font-bold text-[14.5px] inline-flex items-center justify-center gap-2 cursor-pointer transition-colors disabled:opacity-70 overflow-hidden ${
        isSuccess
          ? 'bg-[var(--good)] text-white shadow-[0_8px_24px_rgba(16,185,129,0.32)]'
          : 'bg-[var(--accent)] text-[var(--accent-fg)] shadow-[0_6px_18px_rgba(13,122,95,0.22)] hover:brightness-105'
      } ${className}`}
    >
      <AnimatePresence mode="wait" initial={false}>
        {isLoading ? (
          <motion.span
            key="loading"
            initial={{ opacity: 0, y: 6 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -6 }}
            transition={{ duration: 0.16 }}
            className="inline-flex items-center gap-2"
          >
            <Loader2 className="w-4 h-4 animate-spin" />
            <span>{loadingLabel}</span>
          </motion.span>
        ) : isSuccess ? (
          <motion.span
            key="success"
            initial={{ opacity: 0, scale: 0.7 }}
            animate={{ opacity: 1, scale: 1 }}
            exit={{ opacity: 0 }}
            transition={SNAPPY_SPRING}
            className="inline-flex items-center gap-2"
          >
            <span className="w-5 h-5 rounded-full bg-white/20 inline-flex items-center justify-center">
              <Check className="w-3.5 h-3.5 stroke-[3]" />
            </span>
            <span>{successLabel}</span>
          </motion.span>
        ) : (
          <motion.span
            key="idle"
            initial={{ opacity: 0, y: 6 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -6 }}
            transition={{ duration: 0.16 }}
            className="inline-flex items-center gap-2"
          >
            {icon}
            <span>{idleLabel}</span>
          </motion.span>
        )}
      </AnimatePresence>
    </motion.button>
  );
}
