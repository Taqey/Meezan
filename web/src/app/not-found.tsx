'use client';

import { useEffect } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';

export default function NotFound() {
  const router = useRouter();

  useEffect(() => {
    router.replace('/');
  }, [router]);

  return (
    <div className="min-h-[60vh] grid place-items-center px-4 text-center">
      <div className="max-w-md w-full rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8 shadow-sm">
        <p className="text-[15px] font-bold text-[var(--ink)] mb-3">
          الصفحة غير موجودة — جاري تحويلك للصفحة الرئيسية...
        </p>
        <Link
          href="/"
          className="inline-flex items-center justify-center px-5 py-2 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[13.5px] font-bold no-underline"
        >
          العودة للرئيسية
        </Link>
      </div>
    </div>
  );
}
