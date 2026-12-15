'use client';

import React from 'react';
import Link from 'next/link';
import { LogOut, Mail, Phone, Shield, User } from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { TwoFactorSettingsCard } from '@/components/auth/TwoFactorSettingsCard';
import { PageTransition } from '@/components/motion/MeezanMotion';

export default function SecuritySettingsPage() {
  const { user, loading, logout } = useAuth();

  if (loading) {
    return (
      <div className="max-w-2xl mx-auto px-4 py-12">
        <div className="h-56 rounded-3xl bg-[var(--surface)] border border-[var(--border)] animate-pulse" />
      </div>
    );
  }

  if (!user) {
    return (
      <div className="max-w-md mx-auto px-4 py-16 text-center">
        <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8">
          <Shield className="w-10 h-10 text-[var(--accent)] mx-auto mb-3" />
          <h1 className="text-xl font-extrabold mb-2">حسابك وأمان الدخول</h1>
          <p className="text-[13.5px] text-[var(--ink-secondary)] mb-5">
            سجّل الدخول أولاً لإدارة المصادقة الثنائية (2FA) وإعدادات الأمان.
          </p>
          <div className="flex flex-wrap gap-2.5 justify-center">
            <Link
              href="/login"
              className="px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[13.5px] no-underline"
            >
              تسجيل الدخول
            </Link>
            <Link
              href="/register"
              className="px-5 py-2.5 rounded-full border border-[var(--border-strong)] text-[var(--ink)] font-bold text-[13.5px] no-underline"
            >
              إنشاء حساب
            </Link>
          </div>
        </div>
      </div>
    );
  }

  return (
    <PageTransition className="max-w-2xl mx-auto px-4 py-10 space-y-6">
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-7">
        <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
          <h1 className="text-2xl font-extrabold m-0">حسابي والأمان</h1>
          <button
            type="button"
            onClick={() => void logout()}
            className="px-4 py-2 rounded-full border border-[var(--border-strong)] text-[13px] font-bold inline-flex items-center gap-1.5 cursor-pointer hover:border-[var(--bad)] hover:text-[var(--bad)]"
          >
            <LogOut className="w-4 h-4" />
            <span>خروج</span>
          </button>
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-[13.5px]">
          <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex items-center gap-2.5">
            <User className="w-4 h-4 text-[var(--accent)] shrink-0" />
            <div className="min-w-0">
              <span className="block text-[11px] text-[var(--ink-muted)]">الاسم</span>
              <strong className="truncate block">{user.fullName}</strong>
            </div>
          </div>
          <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex items-center gap-2.5">
            <Mail className="w-4 h-4 text-[var(--accent)] shrink-0" />
            <div className="min-w-0">
              <span className="block text-[11px] text-[var(--ink-muted)]">البريد الإلكتروني</span>
              <strong className="num-ltr truncate block">{user.email}</strong>
            </div>
          </div>
          {user.phoneNumber && (
            <div className="p-3.5 rounded-2xl bg-[var(--bg)] border border-[var(--border)] flex items-center gap-2.5 sm:col-span-2">
              <Phone className="w-4 h-4 text-[var(--accent)] shrink-0" />
              <div>
                <span className="block text-[11px] text-[var(--ink-muted)]">رقم الهاتف</span>
                <strong className="num-ltr">{user.phoneNumber}</strong>
              </div>
            </div>
          )}
        </div>
      </div>

      <TwoFactorSettingsCard />
    </PageTransition>
  );
}
