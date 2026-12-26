import React from 'react';

export interface NumProps {
  children: React.ReactNode;
  className?: string;
}

export function Num({ children, className }: NumProps) {
  return (
    <span
      dir="ltr"
      className={className ? `meezan-num ${className}` : 'meezan-num'}
    >
      {children}
    </span>
  );
}
