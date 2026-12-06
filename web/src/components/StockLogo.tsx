'use client';

import React, { useState } from 'react';

export function StockLogo({
  ticker,
  hasLogo = true,
  size = 32,
  className = '',
}: {
  ticker: string;
  hasLogo?: boolean;
  size?: number;
  className?: string;
}) {
  const [failed, setFailed] = useState(false);
  const cleanTicker = (ticker || '').trim().toUpperCase();

  if (!cleanTicker || !hasLogo || failed) {
    return (
      <span
        style={{ width: size, height: size }}
        className={`rounded-xl bg-[var(--accent-soft)] text-[var(--accent)] font-extrabold text-[11px] grid place-items-center shrink-0 num-ltr border border-[var(--border)] ${className}`}
        aria-hidden="true"
      >
        {cleanTicker.slice(0, 2) || 'EG'}
      </span>
    );
  }

  return (
    <img
      src={`/logos/stocks/${encodeURIComponent(cleanTicker)}.svg`}
      alt=""
      width={size}
      height={size}
      loading="lazy"
      decoding="async"
      onError={() => setFailed(true)}
      style={{ width: size, height: size }}
      className={`rounded-xl object-contain bg-white p-0.5 border border-[var(--border)] shrink-0 ${className}`}
    />
  );
}
