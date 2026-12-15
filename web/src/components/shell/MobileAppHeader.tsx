'use client';

import React from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { ArrowRight, Search } from 'lucide-react';
import { BrandMark } from '@/components/BrandMark';
import { ThemeToggleIcon } from '@/components/AnimatedIcons';

function getScreenInfo(pathname: string): { title: string; showBack: boolean; isHome: boolean } {
  if (pathname === '/') return { title: 'ميزان', showBack: false, isHome: true };
  if (pathname === '/markets') return { title: 'الأسواق المصرية', showBack: false, isHome: false };
  if (pathname.startsWith('/markets/stocks/')) return { title: 'تفاصيل السهم', showBack: true, isHome: false };
  if (pathname.startsWith('/markets/funds/')) return { title: 'تفاصيل الصندوق', showBack: true, isHome: false };
  if (pathname.startsWith('/markets/indices/')) return { title: 'تفاصيل المؤشر', showBack: true, isHome: false };
  if (pathname.startsWith('/learn')) return { title: 'أكاديمية ميزان', showBack: false, isHome: false };
  if (pathname.startsWith('/tools')) return { title: 'أدوات المستثمر', showBack: false, isHome: false };
  if (pathname.startsWith('/settings/security')) return { title: 'حسابي والأمان', showBack: false, isHome: false };
  if (pathname.startsWith('/login')) return { title: 'تسجيل الدخول', showBack: true, isHome: false };
  if (pathname.startsWith('/register')) return { title: 'إنشاء حساب', showBack: true, isHome: false };
  if (pathname.startsWith('/forgot-password')) return { title: 'استعادة الحساب', showBack: true, isHome: false };
  if (pathname.startsWith('/auth/callback')) return { title: 'تأكيد الحساب', showBack: false, isHome: false };
  return { title: 'ميزان', showBack: false, isHome: false };
}

export function MobileAppHeader({
  pathname,
  theme,
  onToggleTheme,
  onOpenSearch,
}: {
  pathname: string;
  theme: 'light' | 'dark';
  onToggleTheme: () => void;
  onOpenSearch: () => void;
}) {
  const router = useRouter();
  const { title, showBack, isHome } = getScreenInfo(pathname);

  return (
    <header className="no-print lg:hidden sticky top-0 z-50 pt-[env(safe-area-inset-top)] backdrop-blur-xl bg-[var(--bg)]/88 border-b border-[var(--border)]/80">
      <div className="h-14 px-4 flex items-center justify-between gap-2">
        <div className="flex items-center gap-2 min-w-0">
          {showBack ? (
            <button
              type="button"
              onClick={() => router.back()}
              aria-label="رجوع"
              className="w-9 h-9 rounded-full bg-[var(--surface)] border border-[var(--border)] grid place-items-center text-[var(--ink)] active:scale-90 transition-transform cursor-pointer"
            >
              <ArrowRight className="w-4 h-4" />
            </button>
          ) : isHome ? (
            <Link href="/" className="no-underline flex items-center">
              <BrandMark compact />
            </Link>
          ) : null}

          {!isHome && (
            <h1 className="text-[16px] font-extrabold text-[var(--ink)] m-0 truncate">
              {title}
            </h1>
          )}
        </div>

        <div className="flex items-center gap-1.5 shrink-0">
          <button
            type="button"
            onClick={onOpenSearch}
            aria-label="بحث سريع"
            className="w-9 h-9 rounded-full bg-[var(--surface)] border border-[var(--border)] text-[var(--ink-secondary)] grid place-items-center active:scale-90 transition-transform cursor-pointer"
          >
            <Search className="w-4 h-4" />
          </button>
          <button
            type="button"
            onClick={onToggleTheme}
            aria-label="تبديل المظهر"
            className="w-9 h-9 rounded-full bg-[var(--surface)] border border-[var(--border)] text-[var(--ink)] grid place-items-center active:scale-90 transition-transform cursor-pointer"
          >
            <ThemeToggleIcon theme={theme} hovered={false} />
          </button>
        </div>
      </div>
    </header>
  );
}
