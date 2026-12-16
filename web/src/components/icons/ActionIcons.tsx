'use client';

import React from 'react';
import { motion } from 'framer-motion';
import type { AnimatedIconProps } from './NavigationIcons';

export function AnimatedCalculatorIcon({
  hovered = false,
  active = false,
  className = 'w-4 h-4',
}: AnimatedIconProps) {
  return (
    <svg
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth={2}
      strokeLinecap="round"
      strokeLinejoin="round"
      className={`${className} overflow-visible`}
    >
      <rect width="16" height="20" x="4" y="2" rx="2" />
      <motion.line
        x1="8"
        x2="16"
        y1="6"
        y2="6"
        style={{ transformOrigin: '12px 6px' }}
        animate={
          active
            ? { scaleX: [0.5, 1.18, 1.06] }
            : hovered
              ? { scaleX: 1.08 }
              : { scaleX: 1 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1] }
            : { type: 'spring', stiffness: 360, damping: 22 }
        }
      />
      <motion.circle
        cx="8"
        cy="12"
        r="0.7"
        fill="currentColor"
        animate={
          active
            ? { scale: [1, 1.85, 1.2] }
            : hovered
              ? { scale: 1.3 }
              : { scale: 1 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1], delay: 0 }
            : { type: 'spring', stiffness: 400, damping: 18, delay: 0 }
        }
      />
      <motion.circle
        cx="12"
        cy="12"
        r="0.7"
        fill="currentColor"
        animate={
          active
            ? { scale: [1, 1.85, 1.2] }
            : hovered
              ? { scale: 1.3 }
              : { scale: 1 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1], delay: 0.05 }
            : { type: 'spring', stiffness: 400, damping: 18, delay: 0.04 }
        }
      />
      <motion.circle
        cx="16"
        cy="12"
        r="0.7"
        fill="currentColor"
        animate={
          active
            ? { scale: [1, 1.85, 1.2] }
            : hovered
              ? { scale: 1.3 }
              : { scale: 1 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1], delay: 0.1 }
            : { type: 'spring', stiffness: 400, damping: 18, delay: 0.08 }
        }
      />
      <motion.circle
        cx="8"
        cy="16"
        r="0.7"
        fill="currentColor"
        animate={
          active
            ? { scale: [1, 1.85, 1.2] }
            : hovered
              ? { scale: 1.3 }
              : { scale: 1 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1], delay: 0.15 }
            : { type: 'spring', stiffness: 400, damping: 18, delay: 0.12 }
        }
      />
      <path d="M12 16h4" />
    </svg>
  );
}

export function AnimatedShieldCheckIcon({
  hovered = false,
  active = false,
  className = 'w-4 h-4',
}: AnimatedIconProps) {
  return (
    <motion.svg
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth={2}
      strokeLinecap="round"
      strokeLinejoin="round"
      className={`${className} overflow-visible`}
      animate={
        active
          ? { scale: [0.92, 1.14, 1.05] }
          : hovered
            ? { scale: 1.05 }
            : { scale: 1 }
      }
      transition={
        active
          ? { duration: 0.4, ease: [0.16, 1, 0.3, 1] }
          : { type: 'spring', stiffness: 360, damping: 22 }
      }
    >
      <path d="M20 13c0 5-3.5 7.5-7.66 8.95a1 1 0 0 1-.67-.01C7.5 20.5 4 18 4 13V6a1 1 0 0 1 1-1c2 0 4.5-1.2 6.24-2.72a1.17 1.17 0 0 1 1.52 0C14.51 3.81 17 5 19 5a1 1 0 0 1 1 1z" />
      <motion.path
        d="m9 12 2 2 4-4"
        style={{ transformOrigin: '12px 12px' }}
        animate={
          active
            ? { pathLength: [0, 1], scale: 1.12 }
            : hovered
              ? { pathLength: 1, scale: 1.12 }
              : { pathLength: 1, scale: 1 }
        }
        transition={
          active
            ? { duration: 0.36, ease: [0.16, 1, 0.3, 1] }
            : { type: 'spring', stiffness: 400, damping: 20 }
        }
      />
    </motion.svg>
  );
}

export function AnimatedHeartIcon({
  hovered = false,
  filled = false,
  active = false,
  className = 'w-4 h-4',
}: {
  hovered?: boolean;
  filled?: boolean;
  active?: boolean;
  className?: string;
}) {
  const isFilled = filled || active;
  return (
    <motion.svg
      viewBox="0 0 24 24"
      fill={isFilled ? 'currentColor' : 'none'}
      stroke="currentColor"
      strokeWidth={2}
      strokeLinecap="round"
      strokeLinejoin="round"
      className={`${className} overflow-visible`}
      animate={
        isFilled
          ? { scale: [1, 1.35, 0.92, 1.16, 1.06] }
          : hovered
            ? { scale: 1.16 }
            : { scale: 1 }
      }
      transition={
        isFilled
          ? { duration: 0.48, ease: [0.16, 1, 0.3, 1] }
          : { type: 'spring', stiffness: 420, damping: 18 }
      }
    >
      <path d="M19 14c1.49-1.46 3-3.21 3-5.5A5.5 5.5 0 0 0 16.5 3c-1.76 0-3 .5-4.5 2-1.5-1.5-2.74-2-4.5-2A5.5 5.5 0 0 0 2 8.5c0 2.3 1.5 4.05 3 5.5l7 7Z" />
    </motion.svg>
  );
}

export function AnimatedSearchIcon({
  hovered = false,
  className = 'w-3.5 h-3.5',
}: {
  hovered?: boolean;
  className?: string;
}) {
  return (
    <motion.svg
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth={2}
      strokeLinecap="round"
      strokeLinejoin="round"
      className={`${className} overflow-visible`}
      animate={{
        rotate: hovered ? -12 : 0,
        scale: hovered ? 1.1 : 1,
      }}
      transition={{ type: 'spring', stiffness: 360, damping: 22 }}
    >
      <circle cx="11" cy="11" r="8" />
      <path d="m21 21-4.3-4.3" />
    </motion.svg>
  );
}
