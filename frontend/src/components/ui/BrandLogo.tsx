import React from 'react';

export interface BrandLogoProps {
  size?: number;
  className?: string;
}

export function BrandLogo({ size = 27, className }: BrandLogoProps) {
  const width = Math.round((size * 175) / 127);

  return (
    <svg
      width={width}
      height={size}
      viewBox="0 0 175 127"
      fill="currentColor"
      aria-hidden="true"
      className={className}
    >
      <path d="M55 0H92V44L52 106H0V83Z" />
      <path d="M123 21H175V44L120 127H83V83Z" />
    </svg>
  );
}
