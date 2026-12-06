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

interface AnimatedIconProps {
  hovered?: boolean;
  active?: boolean;
  className?: string;
}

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
