'use client';

import React from 'react';
import { motion } from 'framer-motion';
import type { AnimatedIconProps } from './NavigationIcons';

export function AnimatedPieChartIcon({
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
      style={{ transformOrigin: '12px 12px' }}
      animate={active ? { rotate: [0, -14, 0] } : { rotate: 0 }}
      transition={{ duration: 0.42, ease: [0.16, 1, 0.3, 1] }}
    >
      <path d="M21.21 15.89A10 10 0 1 1 8 2.83" />
      <motion.path
        d="M22 12A10 10 0 0 0 12 2v10z"
        style={{ transformOrigin: '12px 12px' }}
        animate={
          active
            ? { x: [0.5, 3.2, 2.0], y: [-0.5, -3.2, -2.0], scale: [1, 1.14, 1.05] }
            : hovered
              ? { x: 1.5, y: -1.5, scale: 1.03 }
              : { x: 0, y: 0, scale: 1 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1] }
            : { type: 'spring', stiffness: 360, damping: 22 }
        }
      />
    </motion.svg>
  );
}

export function AnimatedTrendingUpIcon({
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
      <motion.polyline
        points="22 7 13.5 15.5 8.5 10.5 2 17"
        animate={
          active
            ? { pathLength: [0.2, 1], y: [1.2, -1.4, -0.6] }
            : hovered
              ? { pathLength: 1, y: -0.7 }
              : { pathLength: 1, y: 0 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1] }
            : { type: 'spring', stiffness: 340, damping: 22 }
        }
      />
      <motion.polyline
        points="16 7 22 7 22 13"
        animate={
          active
            ? { x: [-1.5, 2.5, 1.5], y: [1.5, -2.5, -1.5] }
            : hovered
              ? { x: 1.3, y: -1.3 }
              : { x: 0, y: 0 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1] }
            : { type: 'spring', stiffness: 380, damping: 20 }
        }
      />
    </svg>
  );
}

export function AnimatedBarChartIcon({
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
      <path d="M3 3v18h18" />
      <motion.line
        x1="8"
        y1="17"
        x2="8"
        y2="13"
        style={{ transformOrigin: '8px 17px' }}
        animate={
          active
            ? { scaleY: [0.35, 1.35, 1.15] }
            : hovered
              ? { scaleY: 1.2 }
              : { scaleY: 1 }
        }
        transition={
          active
            ? { duration: 0.45, ease: [0.16, 1, 0.3, 1], delay: 0 }
            : { type: 'spring', stiffness: 360, damping: 18, delay: 0 }
        }
      />
      <motion.line
        x1="13"
        y1="17"
        x2="13"
        y2="9"
        style={{ transformOrigin: '13px 17px' }}
        animate={
          active
            ? { scaleY: [0.35, 1.25, 0.85] }
            : hovered
              ? { scaleY: 0.82 }
              : { scaleY: 1 }
        }
        transition={
          active
            ? { duration: 0.45, ease: [0.16, 1, 0.3, 1], delay: 0.06 }
            : { type: 'spring', stiffness: 360, damping: 18, delay: 0.05 }
        }
      />
      <motion.line
        x1="18"
        y1="17"
        x2="18"
        y2="6"
        style={{ transformOrigin: '18px 17px' }}
        animate={
          active
            ? { scaleY: [0.35, 1.38, 1.2] }
            : hovered
              ? { scaleY: 1.14 }
              : { scaleY: 1 }
        }
        transition={
          active
            ? { duration: 0.45, ease: [0.16, 1, 0.3, 1], delay: 0.12 }
            : { type: 'spring', stiffness: 360, damping: 18, delay: 0.1 }
        }
      />
    </svg>
  );
}

export function AnimatedLayersIcon({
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
      <motion.path
        d="M12.83 2.18a2 2 0 0 0-1.66 0L2.6 6.08a1 1 0 0 0 0 1.83l8.58 3.91a2 2 0 0 0 1.66 0l8.58-3.9a1 1 0 0 0 0-1.83z"
        animate={
          active
            ? { y: [0, -3.3, -1.9] }
            : hovered
              ? { y: -1.6 }
              : { y: 0 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1] }
            : { type: 'spring', stiffness: 340, damping: 22 }
        }
      />
      <motion.path
        d="M2 12a1 1 0 0 0 .58.91l8.6 3.91a2 2 0 0 0 1.65 0l8.58-3.9A1 1 0 0 0 22 12"
        animate={active ? { y: [0, -0.4, 0] } : { y: 0 }}
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1] }
            : { type: 'spring', stiffness: 340, damping: 22 }
        }
      />
      <motion.path
        d="M2 17a1 1 0 0 0 .58.91l8.6 3.91a2 2 0 0 0 1.65 0l8.58-3.9A1 1 0 0 0 22 17"
        animate={
          active
            ? { y: [0, 3.1, 1.7] }
            : hovered
              ? { y: 1.5 }
              : { y: 0 }
        }
        transition={
          active
            ? { duration: 0.42, ease: [0.16, 1, 0.3, 1] }
            : { type: 'spring', stiffness: 340, damping: 22 }
        }
      />
    </svg>
  );
}

