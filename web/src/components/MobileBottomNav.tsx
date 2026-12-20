'use client';

import React from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { motion } from 'framer-motion';
import { BookOpen, Compass, Home, TrendingUp, User } from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { SNAPPY_SPRING } from '@/components/motion/MeezanMotion';

export function MobileBottomNav() {
  const pathname = usePathname();
  const { user } = useAuth();

  if (pathname.startsWith('/admin')) return null;

  const items = [
    { href: '/', label: 'الرئيسية', icon: Home, match: (p: string) => p === '/' },
    { href: '/markets', label: 'الأسواق', icon: TrendingUp, match: (p: string) => p.startsWith('/markets') },
    { href: '/assistant', label: 'المساعد', icon: Compass, match: (p: string) => p.startsWith('/assistant') },
    { href: '/learn', label: 'الأكاديمية', icon: BookOpen, match: (p: string) => p.startsWith('/learn') },
    {
      href: user ? '/settings/security' : '/login',
      label: user ? 'حسابي' : 'دخول',
      icon: User,
      match: (p: string) =>
        p.startsWith('/settings') || p.startsWith('/login') || p.startsWith('/register') || p.startsWith('/forgot-password'),
    },
  ];

  return (
    <nav
      aria-label="التنقل السريع للجوال"
      className="no-print lg:hidden fixed bottom-0 inset-x-0 z-50 px-3 pb-[calc(0.5rem+env(safe-area-inset-bottom))] pt-1.5 pointer-events-none"
    >
      <div className="pointer-events-auto mx-auto max-w-md rounded-2xl border border-[var(--border-strong)]/80 bg-[var(--surface)]/88 backdrop-blur-xl shadow-[0_10px_36px_rgba(12,27,42,0.18)] px-1.5 py-1.5 grid grid-cols-5 gap-1">
        {items.map((item) => {
          const active = item.match(pathname);
          const Icon = item.icon;
          return (
            <Link
              key={item.href}
              href={item.href}
              className="relative flex flex-col items-center justify-center gap-0.5 py-1.5 rounded-xl no-underline select-none"
            >
              {active && (
                <motion.span
                  layoutId="mobile-nav-active-pill"
                  transition={SNAPPY_SPRING}
                  className="absolute inset-0 rounded-xl bg-[var(--accent-soft)] border border-[var(--accent)]/25"
                >
                  <span className="absolute -top-0.5 left-1/2 -translate-x-1/2 w-5 h-1 rounded-full bg-[var(--accent)] shadow-[0_0_8px_rgba(13,122,95,0.5)]" />
                </motion.span>
              )}
              <motion.span
                animate={{ scale: active ? 1.12 : 1, y: active ? -1.5 : 0 }}
                whileTap={{ scale: 0.88 }}
                transition={SNAPPY_SPRING}
                className={`relative z-10 ${active ? 'text-[var(--accent)]' : 'text-[var(--ink-muted)]'}`}
              >
                <Icon className="w-[18px] h-[18px]" />
              </motion.span>
              <span
                className={`relative z-10 text-[10.5px] leading-tight truncate max-w-full ${
                  active ? 'font-extrabold text-[var(--accent)]' : 'font-semibold text-[var(--ink-secondary)]'
                }`}
              >
                {item.label}
              </span>
            </Link>
          );
        })}
      </div>
    </nav>
  );
}
