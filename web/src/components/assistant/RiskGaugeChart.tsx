'use client';

import React from 'react';
import { motion } from 'framer-motion';

interface RiskGaugeChartProps {
  sScore: number;
  stol: number;
  cap: number;
  profileKey: 'conservative' | 'balanced' | 'aggressive';
}

export function RiskGaugeChart({ sScore, stol, cap, profileKey }: RiskGaugeChartProps) {
  const clamped = Math.max(0, Math.min(100, sScore));
  const radius = 70;
  const circumference = Math.PI * radius; // semi-circle arc length
  const strokeDashoffset = circumference * (1 - clamped / 100);

  const strokeColor =
    profileKey === 'conservative'
      ? '#0ea5e9'
      : profileKey === 'aggressive'
        ? '#8b5cf6'
        : '#10b981';

  return (
    <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex flex-col items-center justify-center gap-2">
      <svg
        viewBox="0 0 180 105"
        className="w-full max-w-[200px] h-auto overflow-visible"
        style={{ direction: 'ltr' }}
        aria-label={`مؤشر المخاطرة ${clamped} من 100`}
      >
        {/* Background Track Arc */}
        <path
          d="M 20 90 A 70 70 0 0 1 160 90"
          fill="none"
          stroke="var(--surface-subtle)"
          strokeWidth="14"
          strokeLinecap="round"
        />
        {/* Active Score Arc */}
        <motion.path
          d="M 20 90 A 70 70 0 0 1 160 90"
          fill="none"
          stroke={strokeColor}
          strokeWidth="14"
          strokeLinecap="round"
          strokeDasharray={circumference}
          initial={{ strokeDashoffset: circumference }}
          animate={{ strokeDashoffset }}
          transition={{ duration: 0.7, ease: [0.22, 1, 0.36, 1] }}
        />
        <text
          x="90"
          y="74"
          textAnchor="middle"
          fill="var(--ink)"
          fontSize="28"
          fontWeight="800"
        >
          {clamped}
        </text>
        <text
          x="90"
          y="92"
          textAnchor="middle"
          fill="var(--ink-muted)"
          fontSize="11"
          fontWeight="700"
        >
          / 100 درجة المخاطرة
        </text>
      </svg>

      {/* Dual visual markers: Stol vs Cap */}
      <div className="w-full grid grid-cols-2 gap-2 pt-1 border-t border-[var(--border)] text-[11.5px]">
        <div className="flex flex-col gap-1">
          <div className="flex items-center justify-between font-bold">
            <span className="text-[var(--ink-secondary)]">رغبتك</span>
            <span className="num-ltr text-[var(--accent)]">{stol}</span>
          </div>
          <div className="h-1.5 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
            <div className="h-full rounded-full bg-[var(--accent)]" style={{ width: `${stol}%` }} />
          </div>
        </div>
        <div className="flex flex-col gap-1">
          <div className="flex items-center justify-between font-bold">
            <span className="text-[var(--ink-secondary)]">قدرتك</span>
            <span className="num-ltr text-[var(--good)]">{cap}</span>
          </div>
          <div className="h-1.5 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
            <div className="h-full rounded-full bg-[var(--good)]" style={{ width: `${cap}%` }} />
          </div>
        </div>
      </div>
    </div>
  );
}
