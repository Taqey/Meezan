'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { AnimatePresence, motion } from 'framer-motion';
import { KeyRound, LogOut, Mail, Phone, Shield, User } from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { TwoFactorSettingsCard } from '@/components/auth/TwoFactorSettingsCard';
import { ProfileEditCard } from '@/components/auth/ProfileEditCard';
import { ChangePasswordCard } from '@/components/auth/ChangePasswordCard';
import {
  AnimatedTabPill,
  MEEZAN_SPRING,
  PageTransition,
  SNAPPY_SPRING,
} from '@/components/motion/MeezanMotion';

type SettingsTab = 'profile' | 'password' | 'security';

const SETTINGS_TABS: Array<{ id: SettingsTab; label: string; icon: typeof User }> = [
  { id: 'profile', label: 'البيانات الشخصية', icon: User },
  { id: 'password', label: 'كلمة المرور', icon: KeyRound },
  { id: 'security', label: 'المصادقة الثنائية', icon: Shield },
];

export default function SecuritySettingsPage() {
  const { user, loading, logout } = useAuth();
  const [activeTab, setActiveTab] = useState<SettingsTab>('profile');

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
        <motion.div
          initial={{ opacity: 0, y: 16, scale: 0.98 }}
          animate={{ opacity: 1, y: 0, scale: 1 }}
          transition={MEEZAN_SPRING}
          className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-8"
        >
          <Shield className="w-10 h-10 text-[var(--accent)] mx-auto mb-3" />
          <h1 className="text-xl font-extrabold mb-2">حسابك وأمان الدخول</h1>
          <p className="text-[13.5px] text-[var(--ink-secondary)] mb-5">
            سجّل الدخول أولاً لتعديل بيانات حسابك وتغيير كلمة المرور وإدارة المصادقة الثنائية (2FA).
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
        </motion.div>
      </div>
    );
  }

  const initials = (user.fullName || user.email || 'U')
    .trim()
    .split(/\s+/)
    .slice(0, 2)
    .map((p) => p[0])
    .join('')
    .toUpperCase();

  return (
    <PageTransition className="max-w-2xl mx-auto px-4 py-10 space-y-5">
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-7">
        <div className="flex flex-wrap items-center justify-between gap-4">
          <div className="flex items-center gap-3.5 min-w-0">
            <motion.div
              whileHover={{ scale: 1.06, rotate: -3 }}
              transition={SNAPPY_SPRING}
              className="w-12 h-12 rounded-2xl bg-[var(--accent-soft)] border border-[var(--accent)]/25 text-[var(--accent)] font-extrabold text-base grid place-items-center shrink-0"
            >
              {initials}
            </motion.div>
            <div className="min-w-0">
              <h1 className="text-xl sm:text-2xl font-extrabold m-0 truncate">{user.fullName}</h1>
              <div className="flex flex-wrap items-center gap-x-3 gap-y-0.5 text-[12.5px] text-[var(--ink-secondary)] mt-0.5">
                <span className="inline-flex items-center gap-1 min-w-0">
                  <Mail className="w-3.5 h-3.5 text-[var(--accent)] shrink-0" />
                  <span className="num-ltr truncate">{user.email}</span>
                </span>
                {user.phoneNumber && (
                  <span className="inline-flex items-center gap-1">
                    <Phone className="w-3.5 h-3.5 text-[var(--accent)] shrink-0" />
                    <span className="num-ltr">{user.phoneNumber}</span>
                  </span>
                )}
              </div>
            </div>
          </div>

          <motion.button
            type="button"
            whileHover={{ scale: 1.03 }}
            whileTap={{ scale: 0.96 }}
            transition={SNAPPY_SPRING}
            onClick={() => void logout()}
            className="px-4 py-2 rounded-full border border-[var(--border-strong)] text-[13px] font-bold inline-flex items-center gap-1.5 cursor-pointer hover:border-[var(--bad)] hover:text-[var(--bad)] transition-colors"
          >
            <LogOut className="w-4 h-4" />
            <span>خروج</span>
          </motion.button>
        </div>

        {/* Fluid sliding tab bar (inspired by Mobile Bottom Menu) */}
        <div
          role="tablist"
          aria-label="أقسام الحساب والأمان"
          className="mt-5 p-1 rounded-full bg-[var(--surface-subtle)] border border-[var(--border)] grid grid-cols-3 gap-1"
        >
          {SETTINGS_TABS.map((tab) => {
            const active = activeTab === tab.id;
            const Icon = tab.icon;
            return (
              <button
                key={tab.id}
                type="button"
                role="tab"
                aria-selected={active}
                onClick={() => setActiveTab(tab.id)}
                className={`relative py-2 px-2 sm:px-3 rounded-full text-[12px] sm:text-[13px] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer transition-colors ${
                  active ? 'text-[var(--accent)]' : 'text-[var(--ink-secondary)] hover:text-[var(--ink)]'
                }`}
              >
                {active && (
                  <AnimatedTabPill
                    layoutId="settings-active-tab-pill"
                    className="bg-[var(--surface)] border border-[var(--accent)]/25 shadow-sm"
                  />
                )}
                <Icon className="relative z-10 w-3.5 h-3.5 shrink-0" />
                <span className="relative z-10 truncate">{tab.label}</span>
              </button>
            );
          })}
        </div>
      </div>

      <AnimatePresence mode="wait">
        {activeTab === 'profile' && (
          <motion.div
            key="tab-profile"
            initial={{ opacity: 0, x: 12 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: -12 }}
            transition={{ duration: 0.22, ease: [0.22, 1, 0.36, 1] }}
          >
            <ProfileEditCard />
          </motion.div>
        )}
        {activeTab === 'password' && (
          <motion.div
            key="tab-password"
            initial={{ opacity: 0, x: 12 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: -12 }}
            transition={{ duration: 0.22, ease: [0.22, 1, 0.36, 1] }}
          >
            <ChangePasswordCard />
          </motion.div>
        )}
        {activeTab === 'security' && (
          <motion.div
            key="tab-security"
            initial={{ opacity: 0, x: 12 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: -12 }}
            transition={{ duration: 0.22, ease: [0.22, 1, 0.36, 1] }}
          >
            <TwoFactorSettingsCard />
          </motion.div>
        )}
      </AnimatePresence>
    </PageTransition>
  );
}
