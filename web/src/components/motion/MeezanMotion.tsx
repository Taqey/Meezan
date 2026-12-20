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

const BURST_ANGLES = [0, 45, 90, 135, 180, 225, 270, 315];

/** Radial spring burst particles shown on success (inspired by Upload Animation V2 & Peak-End rule). */
export function SuccessBurstParticles({ active }: { active: boolean }) {
  return (
    <AnimatePresence>
      {active && (
        <span
          aria-hidden="true"
          className="pointer-events-none absolute inset-0 flex items-center justify-center overflow-visible"
        >
          {BURST_ANGLES.map((deg, idx) => {
            const rad = (deg * Math.PI) / 180;
            const dist = idx % 2 === 0 ? 52 : 38;
            const tx = Math.cos(rad) * dist;
            const ty = Math.sin(rad) * dist;
            return (
              <motion.span
                key={deg}
                initial={{ opacity: 0, scale: 0, x: 0, y: 0 }}
                animate={{
                  opacity: [0, 1, 0],
                  scale: [0, idx % 2 === 0 ? 1.15 : 0.85, 0.3],
                  x: tx,
                  y: ty,
                }}
                exit={{ opacity: 0 }}
                transition={{ duration: 0.58, ease: [0.22, 1, 0.36, 1], delay: idx * 0.015 }}
                className="w-2 h-2 rounded-full bg-[var(--good)] shadow-[0_0_8px_rgba(16,185,129,0.7)]"
              />
            );
          })}
        </span>
      )}
    </AnimatePresence>
  );
}

/** Auth card wrapper with breathing ambient glow that shifts color with action state (Login Animation). */
export function AuthAmbientCard({
  children,
  state = 'idle',
  maxWidthClass = 'max-w-[440px]',
  className = '',
}: {
  children: React.ReactNode;
  state?: MorphButtonState;
  maxWidthClass?: string;
  className?: string;
}) {
  const glowColor =
    state === 'success'
      ? 'bg-[var(--good)]/22'
      : state === 'error'
        ? 'bg-[var(--bad)]/20'
        : 'bg-[var(--accent)]/14';

  return (
    <div className="relative w-full flex items-center justify-center">
      <motion.div
        aria-hidden="true"
        animate={{
          scale: state === 'loading' ? [1, 1.12, 1] : [1, 1.06, 1],
          opacity: state === 'idle' ? [0.65, 0.9, 0.65] : [0.8, 1, 0.8],
        }}
        transition={{
          duration: state === 'loading' ? 1.6 : 5.2,
          repeat: Infinity,
          ease: 'easeInOut',
        }}
        className={`pointer-events-none absolute -top-20 w-[440px] h-[360px] rounded-full blur-3xl transition-colors duration-500 ${glowColor}`}
      />
      <motion.div
        initial={{ opacity: 0, y: 20, scale: 0.975 }}
        animate={{ opacity: 1, y: 0, scale: 1 }}
        transition={MEEZAN_SPRING}
        className={`relative w-full ${maxWidthClass} rounded-3xl bg-[var(--surface)]/95 backdrop-blur-xl border border-[var(--border)] p-6 sm:p-8 shadow-[0_22px_64px_rgba(12,27,42,0.14)] ${className}`}
      >
        {children}
      </motion.div>
    </div>
  );
}

/** Sliding spring pill indicator shared across tab bars and navigation links (Mobile Bottom Menu). */
export function AnimatedTabPill({
  layoutId,
  className = 'bg-[var(--accent-soft)] border border-[var(--accent)]/25',
}: {
  layoutId: string;
  className?: string;
}) {
  return (
    <motion.span
      layoutId={layoutId}
      transition={SNAPPY_SPRING}
      className={`absolute inset-0 rounded-full ${className}`}
    />
  );
}

/** Viewport-triggered reveal entrance for content blocks below the fold. */
export function ScrollReveal({
  children,
  className = '',
  delay = 0,
}: {
  children: React.ReactNode;
  className?: string;
  delay?: number;
}) {
  return (
    <motion.div
      initial={{ opacity: 0, y: 16 }}
      whileInView={{ opacity: 1, y: 0 }}
      viewport={{ once: true, amount: 0.15 }}
      transition={{ duration: 0.36, ease: [0.22, 1, 0.36, 1], delay }}
      className={className}
    >
      {children}
    </motion.div>
  );
}

export function PageTransition({
  children,
  className = '',
}: {
  children: React.ReactNode;
  className?: string;
}) {
  return (
    <motion.div
      initial={{ opacity: 0, y: 12 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.3, ease: [0.22, 1, 0.36, 1] }}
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
      whileTap={{ scale: 0.985, transition: SNAPPY_SPRING }}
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
    <div className="relative w-full">
      <SuccessBurstParticles active={isSuccess} />
      <motion.button
        layout
        type={type}
        onClick={onClick}
        disabled={disabled || isLoading || isSuccess}
        animate={
          isError
            ? { x: [0, -8, 8, -5, 5, 0], transition: { duration: 0.36 } }
            : isSuccess
              ? { scale: [1, 1.035, 1], transition: SNAPPY_SPRING }
              : { x: 0, scale: 1 }
        }
        whileHover={
          !disabled && state === 'idle' ? { scale: 1.015, y: -1, transition: SNAPPY_SPRING } : undefined
        }
        whileTap={
          !disabled && state === 'idle'
            ? { scaleX: 1.025, scaleY: 0.955, transition: SNAPPY_SPRING }
            : undefined
        }
        className={`relative w-full py-3.5 px-5 rounded-full font-bold text-[14.5px] inline-flex items-center justify-center gap-2 cursor-pointer transition-colors disabled:opacity-75 overflow-hidden ${
          isSuccess
            ? 'bg-[var(--good)] text-white shadow-[0_10px_28px_rgba(16,185,129,0.36)]'
            : 'bg-[var(--accent)] text-[var(--accent-fg)] shadow-[0_6px_20px_rgba(13,122,95,0.24)] hover:brightness-105'
        } ${className}`}
      >
        <AnimatePresence mode="wait" initial={false}>
          {isLoading ? (
            <motion.span
              key="loading"
              initial={{ opacity: 0, y: 7 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: -7 }}
              transition={{ duration: 0.16 }}
              className="inline-flex items-center gap-2"
            >
              <Loader2 className="w-4 h-4 animate-spin" />
              <span>{loadingLabel}</span>
            </motion.span>
          ) : isSuccess ? (
            <motion.span
              key="success"
              initial={{ opacity: 0, scale: 0.65 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0 }}
              transition={SNAPPY_SPRING}
              className="inline-flex items-center gap-2"
            >
              <motion.span
                initial={{ scale: 0, rotate: -45 }}
                animate={{ scale: 1, rotate: 0 }}
                transition={{ ...SNAPPY_SPRING, delay: 0.06 }}
                className="w-5 h-5 rounded-full bg-white/25 inline-flex items-center justify-center"
              >
                <Check className="w-3.5 h-3.5 stroke-[3]" />
              </motion.span>
              <span>{successLabel}</span>
            </motion.span>
          ) : (
            <motion.span
              key="idle"
              initial={{ opacity: 0, y: 7 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, y: -7 }}
              transition={{ duration: 0.16 }}
              className="inline-flex items-center gap-2"
            >
              {icon}
              <span>{idleLabel}</span>
            </motion.span>
          )}
        </AnimatePresence>
      </motion.button>
    </div>
  );
}
