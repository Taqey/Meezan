'use client';

import React, { useEffect, useState } from 'react';

export function FundLogoBox({
  src,
  title,
  sizeClass = 'w-11 h-11 rounded-xl p-1',
  textClass = 'text-[12px]',
}: {
  src: string | null;
  title: string;
  sizeClass?: string;
  textClass?: string;
}) {
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    setFailed(false);
  }, [src]);

  return (
    <div
      className={`${sizeClass} bg-white border border-[var(--border)] shrink-0 grid place-items-center overflow-hidden`}
    >
      {src && !failed ? (
        <img
          src={src}
          alt={title}
          onError={() => setFailed(true)}
          className="w-full h-full object-contain"
        />
      ) : (
        <span className={`${textClass} font-extrabold text-[#0b1320]`}>
          {title.slice(0, 2)}
        </span>
      )}
    </div>
  );
}
