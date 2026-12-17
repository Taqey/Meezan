'use client';

import Link from 'next/link';
import { TablePageSkeleton } from '@/components/PageSkeleton';

interface AdminAuthGateProps {
  loading: boolean;
  isAuthorized: boolean;
  children: React.ReactNode;
}

export function AdminAuthGate({ loading, isAuthorized, children }: AdminAuthGateProps) {
  if (loading) {
    return <TablePageSkeleton />;
  }

  if (!isAuthorized) {
    return (
      <div className="min-h-screen grid place-items-center bg-[var(--bg)] p-6">
        <div className="max-w-md w-full rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8 text-center shadow-sm">
          <h1 className="text-xl font-extrabold mb-2">منطقة الإدارة المحمية</h1>
          <p className="text-[14px] text-[var(--ink-secondary)] mb-5">
            هذه اللوحة مخصصة لحسابات الإدارة (<span className="num-ltr">Role: Admin</span>) فقط.
          </p>
          <Link
            href="/login"
            className="inline-block px-6 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold no-underline"
          >
            تسجيل الدخول بحساب الإدارة
          </Link>
        </div>
      </div>
    );
  }

  return <>{children}</>;
}
