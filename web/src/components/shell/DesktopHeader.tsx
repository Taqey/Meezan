'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { motion } from 'framer-motion';
import { ArrowLeft, LogIn, LogOut, Shield } from 'lucide-react';
import { BrandMark } from '@/components/BrandMark';
import { AnimatedSearchIcon, ThemeToggleIcon } from '@/components/AnimatedIcons';
import { AnimatedTabPill, SNAPPY_SPRING } from '@/components/motion/MeezanMotion';
import type { AuthUser } from '@/lib/api';

const NAV_LINKS = [
  { href: '/assistant', label: 'المساعد الاقتصادي' },
  { href: '/markets', label: 'الأسواق' },
  { href: '/learn', label: 'الأكاديمية' },
  { href: '/tools', label: 'أدوات المستثمر' },
];

export function DesktopHeader({
  pathname,
  user,
  isAdmin,
  theme,
  onToggleTheme,
  onOpenSearch,
  onLogout,
}: {
  pathname: string;
  user: AuthUser | null;
  isAdmin: boolean;
  theme: 'light' | 'dark';
  onToggleTheme: () => void;
  onOpenSearch: () => void;
  onLogout: () => void;
}) {
  const [themeHovered, setThemeHovered] = useState(false);
  const [searchHovered, setSearchHovered] = useState(false);

  return (
    <header className="no-print hidden lg:block sticky top-0 z-50 h-[72px] backdrop-blur-md bg-[var(--bg)]/85 border-b border-[var(--border)]">
      <div className="max-w-[1240px] mx-auto px-6 h-full flex items-center justify-between gap-4">
        <Link href="/" className="flex-shrink-0 no-underline">
          <BrandMark />
        </Link>

        <nav className="flex items-center gap-1 whitespace-nowrap" aria-label="التنقل الرئيسي">
          {NAV_LINKS.map((item) => {
            const active = pathname === item.href || pathname.startsWith(item.href + '/');
            return (
              <Link
                key={item.href}
                href={item.href}
                className={`relative px-3.5 py-2 rounded-full text-[14px] font-semibold transition-colors no-underline ${
                  active
                    ? 'text-[var(--accent)] font-bold'
                    : 'text-[var(--ink-secondary)] hover:text-[var(--ink)] hover:bg-[var(--surface-subtle)]'
                }`}
              >
                {active && <AnimatedTabPill layoutId="desktop-nav-active-pill" />}
                <span className="relative z-10">{item.label}</span>
              </Link>
            );
          })}
          {isAdmin && (
            <Link
              href="/admin"
              className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full text-[13.5px] font-bold text-[var(--gold)] bg-[var(--gold-soft)] no-underline"
            >
              <Shield className="w-3.5 h-3.5" />
              <span>الإدارة</span>
            </Link>
          )}
        </nav>

        <div className="flex items-center gap-2">
          <motion.button
            type="button"
            whileHover={{ scale: 1.03 }}
            whileTap={{ scale: 0.96 }}
            transition={SNAPPY_SPRING}
            onClick={onOpenSearch}
            onMouseEnter={() => setSearchHovered(true)}
            onMouseLeave={() => setSearchHovered(false)}
            className="group inline-flex items-center gap-2 px-3 py-1.5 rounded-full border border-[var(--border)] bg-[var(--surface)] text-[var(--ink-muted)] text-[12.5px] font-semibold whitespace-nowrap hover:border-[var(--accent)] cursor-pointer transition-colors"
            aria-label="بحث سريع"
          >
            <AnimatedSearchIcon hovered={searchHovered} className="w-3.5 h-3.5" />
            <span>بحث سريع</span>
            <kbd className="num-ltr px-1.5 py-0.5 text-[11px] rounded bg-[var(--surface-subtle)]">Ctrl+K</kbd>
          </motion.button>

          <button
            type="button"
            onClick={onToggleTheme}
            onMouseEnter={() => setThemeHovered(true)}
            onMouseLeave={() => setThemeHovered(false)}
            onFocus={() => setThemeHovered(true)}
            onBlur={() => setThemeHovered(false)}
            className="w-9 h-9 rounded-full border border-[var(--border)] bg-[var(--surface)] text-[var(--ink)] grid place-items-center cursor-pointer hover:border-[var(--accent)] active:scale-90 transition-all"
            aria-label="تبديل المظهر"
          >
            <ThemeToggleIcon theme={theme} hovered={themeHovered} />
          </button>

          {user ? (
            <div className="flex items-center gap-2">
              <Link
                href="/settings/security"
                className="px-3 py-1.5 rounded-full bg-[var(--surface)] border border-[var(--border)] text-[12.5px] font-bold text-[var(--ink)] no-underline hover:border-[var(--accent)]"
              >
                {user.fullName}
              </Link>
              <button
                type="button"
                onClick={onLogout}
                className="w-9 h-9 rounded-full border border-[var(--border)] bg-[var(--surface)] text-[var(--bad)] grid place-items-center cursor-pointer"
                aria-label="تسجيل الخروج"
              >
                <LogOut className="w-4 h-4" />
              </button>
            </div>
          ) : (
            <Link
              href="/login"
              className="group inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full border border-[var(--border-strong)] bg-[var(--surface)] text-[13px] font-bold whitespace-nowrap text-[var(--ink)] hover:border-[var(--accent)] no-underline transition-colors"
            >
              <LogIn className="w-3.5 h-3.5 transition-transform duration-200 group-hover:-translate-x-0.5" />
              <span>دخول</span>
            </Link>
          )}

          <Link
            href="/assistant"
            className="group inline-flex items-center gap-1.5 px-4 py-2 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[13.5px] font-bold no-underline transition-transform active:scale-[0.98]"
          >
            <span>ابدأ خطتك</span>
            <ArrowLeft className="w-3.5 h-3.5 transition-transform duration-200 group-hover:-translate-x-1" />
          </Link>
        </div>
      </div>
    </header>
  );
}
