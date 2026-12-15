'use client';

import React from 'react';
import Link from 'next/link';
import { UserPlus } from 'lucide-react';

export function GuestSaveBanner() {
  return (
    <div className="no-print rounded-2xl border border-[var(--accent)] bg-[var(--accent-soft)] p-4 sm:p-5 flex flex-wrap items-center justify-between gap-4">
      <div>
        <strong className="block text-[15px] text-[var(--ink)] mb-0.5">
          تحب تسجّل حسابك عشان نحفظ خطتك المالية؟
        </strong>
        <p className="text-[13.5px] text-[var(--ink-secondary)] m-0">
          بالتسجيل تقدر تضيف استثماراتك الحالية وميزان يقولك تعيد توزيعها إزاي أو توجه فلوسك الجديدة فين من أي جهاز.
        </p>
      </div>
      <div className="flex items-center gap-2">
        <Link
          href="/register"
          className="inline-flex items-center gap-1.5 px-4 py-2 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[13px] font-bold no-underline"
        >
          <UserPlus className="w-4 h-4" />
          <span>سجّل واحفظ خطتك</span>
        </Link>
        <Link
          href="/login"
          className="px-4 py-2 rounded-full bg-[var(--surface)] border border-[var(--border-strong)] text-[13px] font-bold no-underline text-[var(--ink)]"
        >
          لدي حساب
        </Link>
      </div>
    </div>
  );
}
