'use client';

import React, { useState } from 'react';
import { resolveAssetLogo } from '@/lib/resolveAssetLogo';

export interface AssetAvatarProps {
  kind: 'stock' | 'fund';
  code: string;
  name: string;
  logo?: string;
  size?: 'sm' | 'md' | 'lg';
}

const SIZE_CLASSES: Record<'sm' | 'md' | 'lg', string> = {
  sm: 'h-9 w-9 text-[14px]',
  md: 'h-11 w-11 text-[16px]',
  lg: 'h-14 w-14 text-[20px]',
};

export function AssetAvatar({ kind, code, name, logo, size = 'md' }: AssetAvatarProps) {
  const [failed, setFailed] = useState(false);

  const src =
    logo && (logo.startsWith('/') || logo.startsWith('http'))
      ? logo
      : kind === 'stock'
        ? resolveAssetLogo('stock', code)
        : logo
          ? resolveAssetLogo('manager', logo)
          : null;

  const fallbackLetter = (name.trim()[0] || code.trim()[0] || 'م').toUpperCase();

  if (!src || failed) {
    return (
      <span
        aria-hidden="true"
        className={`inline-flex shrink-0 items-center justify-center rounded-full border border-[#C4D3CB] bg-[#EFF5F1] font-heading font-semibold text-[#06281E] ${SIZE_CLASSES[size]}`}
      >
        {fallbackLetter}
      </span>
    );
  }

  return (
    <span
      className={`inline-flex shrink-0 items-center justify-center overflow-hidden rounded-full border border-[#C4D3CB]/80 bg-white p-1.5 ${SIZE_CLASSES[size]}`}
    >
      <img
        src={src}
        alt=""
        loading="lazy"
        onError={() => setFailed(true)}
        className="h-full w-full object-contain"
      />
    </span>
  );
}
