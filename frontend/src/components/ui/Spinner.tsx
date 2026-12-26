import React from 'react';

export interface SpinnerProps {
  size?: number;
  className?: string;
}

export function Spinner({ size = 28, className }: SpinnerProps) {
  return (
    <span
      role="status"
      aria-label="جاري التحميل"
      className={
        className
          ? `inline-flex items-center justify-center ${className}`
          : 'inline-flex items-center justify-center'
      }
    >
      <svg
        width={size}
        height={size}
        viewBox="0 0 24 24"
        fill="none"
        aria-hidden="true"
        className="meezan-spinner"
      >
        <circle
          cx="12"
          cy="12"
          r="9.5"
          stroke="currentColor"
          strokeOpacity="0.18"
          strokeWidth="2.75"
        />
        <path
          d="M21.5 12a9.5 9.5 0 0 0-9.5-9.5"
          stroke="#10B981"
          strokeWidth="2.75"
          strokeLinecap="round"
        />
      </svg>
    </span>
  );
}
