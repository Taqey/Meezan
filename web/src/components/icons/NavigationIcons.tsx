'use client';

import React from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { ArrowDown } from 'lucide-react';

const SUN_RAYS = Array.from({ length: 8 }, (_, i) => {
  const angle = (i * Math.PI) / 4;
  return {
    dx: Math.cos(angle),
    dy: Math.sin(angle),
  };
});

export function ThemeToggleIcon({
  theme,
  hovered,
}: {
  theme: 'light' | 'dark';
  hovered: boolean;
}) {
  return (
    <AnimatePresence mode="wait" initial={false}>
      {theme === 'dark' ? (
        <motion.svg
          key="sun"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth={2}
          strokeLinecap="round"
          strokeLinejoin="round"
          className="w-4 h-4 overflow-visible"
          initial={{ rotate: -90, scale: 0.45, opacity: 0 }}
          animate={{ rotate: 0, scale: 1, opacity: 1 }}
          exit={{ rotate: 90, scale: 0.45, opacity: 0 }}
          transition={{ duration: 0.24, ease: [0.16, 1, 0.3, 1] }}
        >
          <motion.circle
            cx="12"
            cy="12"
            r="4"
            style={{ transformOrigin: '12px 12px' }}
            animate={{ scale: hovered ? 1.16 : 1 }}
            transition={{ type: 'spring', stiffness: 360, damping: 22 }}
          />
          <motion.g
            style={{ transformOrigin: '12px 12px' }}
            animate={{ rotate: hovered ? 22.5 : 0 }}
            transition={{ type: 'spring', stiffness: 300, damping: 20 }}
          >
            {SUN_RAYS.map((ray, idx) => (
              <motion.line
                key={idx}
                x1={Number((12 + ray.dx * 6.5).toFixed(2))}
                y1={Number((12 + ray.dy * 6.5).toFixed(2))}
                x2={Number((12 + ray.dx * 9).toFixed(2))}
                y2={Number((12 + ray.dy * 9).toFixed(2))}
                animate={{
                  x: hovered ? ray.dx * 1.4 : 0,
                  y: hovered ? ray.dy * 1.4 : 0,
                }}
                transition={{ type: 'spring', stiffness: 340, damping: 22 }}
              />
            ))}
          </motion.g>
        </motion.svg>
      ) : (
        <motion.svg
          key="moon"
          viewBox="0 0 24 24"
          fill="none"
          stroke="currentColor"
          strokeWidth={2}
          strokeLinecap="round"
          strokeLinejoin="round"
          className="w-4 h-4 overflow-visible"
          initial={{ rotate: 90, scale: 0.45, opacity: 0 }}
          animate={{ rotate: 0, scale: 1, opacity: 1 }}
          exit={{ rotate: -90, scale: 0.45, opacity: 0 }}
          transition={{ duration: 0.24, ease: [0.16, 1, 0.3, 1] }}
        >
          <motion.path
            d="M12 3a6 6 0 0 0 9 9 9 9 0 1 1-9-9Z"
            style={{ transformOrigin: '12px 12px' }}
            animate={{
              rotate: hovered ? -18 : 0,
              scale: hovered ? 1.08 : 1,
            }}
            transition={{ type: 'spring', stiffness: 320, damping: 20 }}
          />
          <motion.path
            d="M18.5 4.2v2.4M17.3 5.4h2.4"
            strokeWidth={1.7}
            style={{ transformOrigin: '18.5px 5.4px' }}
            animate={{
              opacity: hovered ? 1 : 0,
              scale: hovered ? 1 : 0.25,
            }}
            transition={{ duration: 0.18, ease: [0.16, 1, 0.3, 1] }}
          />
          <motion.circle
            cx="20.5"
            cy="9.5"
            r="0.75"
            fill="currentColor"
            stroke="none"
            style={{ transformOrigin: '20.5px 9.5px' }}
            animate={{
              opacity: hovered ? 1 : 0,
              scale: hovered ? 1 : 0.25,
            }}
            transition={{ duration: 0.2, delay: hovered ? 0.04 : 0, ease: [0.16, 1, 0.3, 1] }}
          />
        </motion.svg>
      )}
    </AnimatePresence>
  );
}

export function HamburgerIcon({
  open,
  hovered,
}: {
  open: boolean;
  hovered: boolean;
}) {
  return (
    <svg
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      strokeWidth={2.1}
      strokeLinecap="round"
      className="w-5 h-5"
    >
      <motion.line
        x1="4"
        y1="6"
        x2="20"
        y2="6"
        style={{ transformOrigin: '12px 6px' }}
        animate={
          open
            ? { y: 6, rotate: 45, scaleX: 1 }
            : hovered
              ? { y: 0, rotate: 0, scaleX: 0.85 }
              : { y: 0, rotate: 0, scaleX: 1 }
        }
        transition={{ type: 'spring', stiffness: 380, damping: 26 }}
      />
      <motion.line
        x1="4"
        y1="12"
        x2="20"
        y2="12"
        style={{ transformOrigin: '12px 12px' }}
        animate={
          open
            ? { opacity: 0, scaleX: 0, x: 0 }
            : hovered
              ? { opacity: 1, scaleX: 0.62, x: 2 }
              : { opacity: 1, scaleX: 1, x: 0 }
        }
        transition={{ duration: 0.18, ease: [0.16, 1, 0.3, 1] }}
      />
      <motion.line
        x1="4"
        y1="18"
        x2="20"
        y2="18"
        style={{ transformOrigin: '12px 18px' }}
        animate={open ? { y: -6, rotate: -45 } : { y: 0, rotate: 0 }}
        transition={{ type: 'spring', stiffness: 380, damping: 26 }}
      />
    </svg>
  );
}

export function PlusMinusIcon({
  expanded,
  hovered = false,
}: {
  expanded: boolean;
  hovered?: boolean;
}) {
  return (
    <svg
      viewBox="0 0 16 16"
      fill="none"
      stroke="currentColor"
      strokeWidth={1.85}
      strokeLinecap="round"
      className="w-3.5 h-3.5"
    >
      <line x1="3.5" y1="8" x2="12.5" y2="8" />
      <motion.line
        x1="8"
        y1="3.5"
        x2="8"
        y2="12.5"
        style={{ transformOrigin: '8px 8px' }}
        animate={{
          rotate: expanded ? 90 : hovered ? 90 : 0,
          opacity: expanded ? 0 : 1,
          scaleY: expanded ? 0.2 : 1,
        }}
        transition={{ duration: 0.18, ease: [0.16, 1, 0.3, 1] }}
      />
    </svg>
  );
}

export function SortDirectionArrow({
  dir,
  hovered = false,
  className = 'w-3.5 h-3.5',
}: {
  dir: 'asc' | 'desc';
  hovered?: boolean;
  className?: string;
}) {
  return (
    <motion.span
      className="inline-flex shrink-0"
      animate={{
        rotate: dir === 'asc' ? 180 : 0,
        y: hovered ? (dir === 'desc' ? 2 : -2) : 0,
      }}
      transition={{ type: 'spring', stiffness: 360, damping: 24 }}
    >
      <ArrowDown className={className} />
    </motion.span>
  );
}

export interface AnimatedIconProps {
  hovered?: boolean;
  active?: boolean;
  className?: string;
}

