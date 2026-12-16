'use client';

import React from 'react';

export function EntityAvatar({
  logoPath,
  label,
  size = 24,
}: {
  logoPath: string | null;
  label: string;
  size?: number;
}) {
  if (logoPath) {
    return (
      <img
        src={logoPath}
        alt=""
        width={size}
        height={size}
        loading="lazy"
        decoding="async"
        style={{ width: size, height: size }}
        className="rounded-lg object-cover bg-[var(--bg)] border border-[var(--border)] shrink-0"
      />
    );
  }
  return (
    <span
      style={{ width: size, height: size }}
      className="rounded-lg bg-[var(--accent-soft)] text-[var(--accent)] font-extrabold text-[10.5px] grid place-items-center shrink-0"
    >
      {label.slice(0, 1)}
    </span>
  );
}
