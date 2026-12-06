'use client';

import React, { useState } from 'react';
import { motion } from 'framer-motion';

export function BrandMark({ compact = false }: { compact?: boolean }) {
  const [hovered, setHovered] = useState(false);

  return (
    <span
      onMouseEnter={() => setHovered(true)}
      onMouseLeave={() => setHovered(false)}
      className="inline-flex items-center gap-2.5 select-none"
    >
      <span
        className="w-9 h-9 rounded-[10px] overflow-hidden flex-shrink-0 inline-flex border border-emerald-500/35 shadow-sm"
        aria-hidden="true"
      >
        <svg viewBox="0 0 36 36" fill="none" className="w-full h-full block">
          <rect width="36" height="36" rx="10" fill="#0B1320" />
          <path d="M18 8V27" stroke="#10B981" strokeWidth="2.2" strokeLinecap="round" />
          <motion.path
            d="M10 13.5L18 11L26 13.5"
            stroke="#F8FAFC"
            strokeWidth="2"
            strokeLinecap="round"
            strokeLinejoin="round"
            style={{ transformOrigin: '18px 11px' }}
            animate={hovered ? { rotate: [0, -7, 5, 0] } : { rotate: 0 }}
            transition={{ duration: 0.55, ease: 'easeInOut' }}
          />
          <motion.path
            d="M8.5 21.5C8.5 23.1569 9.84315 24.5 11.5 24.5C13.1569 24.5 14.5 23.1569 14.5 21.5L11.5 15L8.5 21.5Z"
            fill="#10B981"
            fillOpacity="0.24"
            stroke="#10B981"
            strokeWidth="1.6"
            strokeLinejoin="round"
            animate={hovered ? { y: [0, 1.8, -1.2, 0] } : { y: 0 }}
            transition={{ duration: 0.55, ease: 'easeInOut' }}
          />
          <motion.path
            d="M21.5 20C21.5 21.6569 22.8431 23 24.5 23C26.1569 23 27.5 21.6569 27.5 20L24.5 13.5L21.5 20Z"
            fill="#10B981"
            fillOpacity="0.24"
            stroke="#10B981"
            strokeWidth="1.6"
            strokeLinejoin="round"
            animate={hovered ? { y: [0, -1.8, 1.2, 0] } : { y: 0 }}
            transition={{ duration: 0.55, ease: 'easeInOut' }}
          />
          <path d="M13.5 27.5H22.5" stroke="#F8FAFC" strokeWidth="2" strokeLinecap="round" />
        </svg>
      </span>
      <span className="flex flex-col leading-tight">
        <strong className="text-[18px] font-extrabold tracking-tight text-[var(--ink)]">ميزان</strong>
        {!compact && (
          <small className="text-[11.5px] font-semibold text-[var(--accent)] whitespace-nowrap">
            المساعد الاقتصادي
          </small>
        )}
      </span>
    </span>
  );
}
