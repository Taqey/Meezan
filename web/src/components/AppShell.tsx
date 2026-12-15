'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { usePathname, useRouter } from 'next/navigation';
import { AnimatePresence, MotionConfig, motion } from 'framer-motion';
import {
  ArrowLeft,
  LogIn,
  LogOut,
  Search,
  Shield,
  X,
} from 'lucide-react';
import { BrandMark } from './BrandMark';
import { AnimatedSearchIcon, HamburgerIcon, ThemeToggleIcon } from './AnimatedIcons';
import { MobileBottomNav } from './MobileBottomNav';
import { useAuth } from '@/context/AuthContext';
import { apiFetch } from '@/lib/api';

interface SearchResults {
  funds: Array<{ id: number; slug: string; nameAr: string; return1Y?: number; isIslamic?: boolean }>;
  stocks: Array<{ id: number; ticker: string; nameAr?: string; nameEn?: string }>;
  indices: Array<{ id: number; code: string; nameAr?: string }>;
}

const NAV_LINKS = [
  { href: '/assistant', label: 'المساعد الاقتصادي' },
  { href: '/markets', label: 'الأسواق' },
  { href: '/learn', label: 'الأكاديمية' },
  { href: '/tools', label: 'أدوات المستثمر' },
];

export function AppShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const router = useRouter();
  const { user, isAdmin, logout } = useAuth();

  const [theme, setTheme] = useState<'light' | 'dark'>('light');
  const [themeHovered, setThemeHovered] = useState(false);
  const [menuHovered, setMenuHovered] = useState(false);
  const [searchHovered, setSearchHovered] = useState(false);
  const [drawerOpen, setDrawerOpen] = useState(false);
  const [cmdOpen, setCmdOpen] = useState(false);
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<SearchResults>({ funds: [], stocks: [], indices: [] });
  const [searching, setSearching] = useState(false);

  const isFullScreenRoute = pathname === '/assistant' || pathname.startsWith('/admin');

  useEffect(() => {
    const saved = localStorage.getItem('meezan_theme');
    const initial: 'light' | 'dark' =
      saved === 'dark' || saved === 'light'
        ? saved
        : window.matchMedia('(prefers-color-scheme: dark)').matches
          ? 'dark'
          : 'light';
    setTheme(initial);
    document.documentElement.setAttribute('data-theme', initial);
  }, []);

  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault();
        setCmdOpen((v) => !v);
      } else if (e.key === 'Escape') {
        setCmdOpen(false);
        setDrawerOpen(false);
      }
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, []);

  useEffect(() => {
    if (!cmdOpen) return;
    const term = query.trim();
    if (!term) {
      setResults({ funds: [], stocks: [], indices: [] });
      return;
    }
    const timer = setTimeout(async () => {
      setSearching(true);
      try {
        const data = await apiFetch<SearchResults>(`/api/public/search?q=${encodeURIComponent(term)}`);
        setResults(data);
      } catch {
        setResults({ funds: [], stocks: [], indices: [] });
      } finally {
        setSearching(false);
      }
    }, 180);
    return () => clearTimeout(timer);
  }, [query, cmdOpen]);

  const toggleTheme = () => {
    const next = theme === 'dark' ? 'light' : 'dark';
    setTheme(next);
    document.documentElement.setAttribute('data-theme', next);
    localStorage.setItem('meezan_theme', next);
  };

  const navigateFromSearch = (href: string) => {
    setCmdOpen(false);
    setQuery('');
    router.push(href);
  };

  return (
    <MotionConfig reducedMotion="user">
    <div className="min-h-screen flex flex-col pb-20 lg:pb-0">
      {!isFullScreenRoute && (
        <header className="no-print sticky top-0 z-50 h-[60px] lg:h-[72px] backdrop-blur-md bg-[var(--bg)]/85 border-b border-[var(--border)]">
          <div className="max-w-[1240px] mx-auto px-4 sm:px-6 h-full flex items-center justify-between gap-4">
            <Link href="/" className="flex-shrink-0 no-underline">
              <BrandMark />
            </Link>

            <nav className="hidden lg:flex items-center gap-1 whitespace-nowrap" aria-label="التنقل الرئيسي">
              {NAV_LINKS.map((item) => {
                const active = pathname === item.href || pathname.startsWith(item.href + '/');
                return (
                  <Link
                    key={item.href}
                    href={item.href}
                    className={`relative px-3.5 py-2 rounded-full text-[14px] font-semibold transition-colors no-underline ${
                      active
                        ? 'text-[var(--accent)] bg-[var(--accent-soft)] font-bold'
                        : 'text-[var(--ink-secondary)] hover:text-[var(--ink)] hover:bg-[var(--surface-subtle)]'
                    }`}
                  >
                    {item.label}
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
              <button
                type="button"
                onClick={() => setCmdOpen(true)}
                onMouseEnter={() => setSearchHovered(true)}
                onMouseLeave={() => setSearchHovered(false)}
                className="group hidden sm:inline-flex items-center gap-2 px-3 py-1.5 rounded-full border border-[var(--border)] bg-[var(--surface)] text-[var(--ink-muted)] text-[12.5px] font-semibold whitespace-nowrap hover:border-[var(--accent)] cursor-pointer transition-colors"
                aria-label="بحث سريع"
              >
                <AnimatedSearchIcon hovered={searchHovered} className="w-3.5 h-3.5" />
                <span>بحث سريع</span>
                <kbd className="num-ltr px-1.5 py-0.5 text-[11px] rounded bg-[var(--surface-subtle)]">Ctrl+K</kbd>
              </button>

              <button
                type="button"
                onClick={toggleTheme}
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
                <div className="hidden sm:flex items-center gap-2">
                  <Link
                    href="/settings/security"
                    className="px-3 py-1.5 rounded-full bg-[var(--surface)] border border-[var(--border)] text-[12.5px] font-bold text-[var(--ink)] no-underline hover:border-[var(--accent)]"
                  >
                    {user.fullName}
                  </Link>
                  <button
                    type="button"
                    onClick={logout}
                    className="w-9 h-9 rounded-full border border-[var(--border)] bg-[var(--surface)] text-[var(--bad)] grid place-items-center cursor-pointer"
                    aria-label="تسجيل الخروج"
                  >
                    <LogOut className="w-4 h-4" />
                  </button>
                </div>
              ) : (
                <Link
                  href="/login"
                  className="group hidden sm:inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full border border-[var(--border-strong)] bg-[var(--surface)] text-[13px] font-bold whitespace-nowrap text-[var(--ink)] hover:border-[var(--accent)] no-underline transition-colors"
                >
                  <LogIn className="w-3.5 h-3.5 transition-transform duration-200 group-hover:-translate-x-0.5" />
                  <span>دخول</span>
                </Link>
              )}

              <Link
                href="/assistant"
                className="group hidden lg:inline-flex items-center gap-1.5 px-4 py-2 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[13.5px] font-bold no-underline transition-transform active:scale-[0.98]"
              >
                <span>ابدأ خطتك</span>
                <ArrowLeft className="w-3.5 h-3.5 transition-transform duration-200 group-hover:-translate-x-1" />
              </Link>

              <button
                type="button"
                onClick={() => setDrawerOpen((v) => !v)}
                onMouseEnter={() => setMenuHovered(true)}
                onMouseLeave={() => setMenuHovered(false)}
                onFocus={() => setMenuHovered(true)}
                onBlur={() => setMenuHovered(false)}
                className="lg:hidden w-9 h-9 rounded-xl border border-[var(--border)] bg-[var(--surface)] grid place-items-center cursor-pointer hover:border-[var(--accent)] active:scale-90 transition-all"
                aria-label="فتح القائمة"
              >
                <HamburgerIcon open={drawerOpen} hovered={menuHovered} />
              </button>
            </div>
          </div>
        </header>
      )}

      {/* Mobile Drawer */}
      <AnimatePresence>
        {drawerOpen && !isFullScreenRoute && (
          <>
            <motion.div
              initial={{ opacity: 0 }}
              animate={{ opacity: 1 }}
              exit={{ opacity: 0 }}
              onClick={() => setDrawerOpen(false)}
              className="fixed inset-0 z-50 bg-black/45 lg:hidden"
            />
            <motion.aside
              initial={{ x: '100%' }}
              animate={{ x: 0 }}
              exit={{ x: '100%' }}
              transition={{ duration: 0.24, ease: [0.2, 0.8, 0.2, 1] }}
              className="fixed top-0 right-0 bottom-0 w-72 z-50 bg-[var(--surface)] border-l border-[var(--border)] p-5 flex flex-col gap-5 lg:hidden"
            >
              <div className="flex items-center justify-between pb-3 border-b border-[var(--border)]">
                <BrandMark compact />
                <button
                  type="button"
                  onClick={() => setDrawerOpen(false)}
                  className="w-8 h-8 rounded-lg border border-[var(--border)] grid place-items-center cursor-pointer hover:border-[var(--accent)] transition-colors group"
                >
                  <X className="w-4 h-4 transition-transform duration-200 group-hover:rotate-90" />
                </button>
              </div>
              <nav className="flex flex-col gap-1.5">
                <Link href="/" onClick={() => setDrawerOpen(false)} className="px-3 py-2.5 rounded-xl font-bold no-underline hover:bg-[var(--surface-subtle)]">
                  الرئيسية
                </Link>
                {NAV_LINKS.map((item) => (
                  <Link
                    key={item.href}
                    href={item.href}
                    onClick={() => setDrawerOpen(false)}
                    className="px-3 py-2.5 rounded-xl font-semibold no-underline hover:bg-[var(--surface-subtle)]"
                  >
                    {item.label}
                  </Link>
                ))}
                {isAdmin && (
                  <Link href="/admin" onClick={() => setDrawerOpen(false)} className="px-3 py-2.5 rounded-xl font-bold text-[var(--gold)] no-underline">
                    لوحة الإدارة
                  </Link>
                )}
              </nav>
              <div className="mt-auto pt-3 border-t border-[var(--border)] flex flex-col gap-2">
                {user ? (
                  <button
                    type="button"
                    onClick={() => {
                      logout();
                      setDrawerOpen(false);
                    }}
                    className="w-full py-2.5 rounded-xl border border-[var(--border)] text-[var(--bad)] font-bold"
                  >
                    تسجيل الخروج ({user.fullName})
                  </button>
                ) : (
                  <Link
                    href="/login"
                    onClick={() => setDrawerOpen(false)}
                    className="w-full py-2.5 rounded-xl bg-[var(--accent)] text-[var(--accent-fg)] text-center font-bold no-underline"
                  >
                    تسجيل الدخول / حساب جديد
                  </Link>
                )}
              </div>
            </motion.aside>
          </>
        )}
      </AnimatePresence>

      {/* Ctrl+K Command Palette */}
      <AnimatePresence>
        {cmdOpen && (
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            onClick={() => setCmdOpen(false)}
            className="fixed inset-0 z-[70] bg-black/50 backdrop-blur-sm flex items-start justify-center pt-24 px-4"
          >
            <motion.div
              initial={{ opacity: 0, y: -14, scale: 0.97 }}
              animate={{ opacity: 1, y: 0, scale: 1 }}
              exit={{ opacity: 0, y: -10, scale: 0.97 }}
              transition={{ duration: 0.22, ease: [0.16, 1, 0.3, 1] }}
              onClick={(e) => e.stopPropagation()}
              className="w-full max-w-xl rounded-2xl bg-[var(--surface)] border border-[var(--border-strong)] shadow-2xl overflow-hidden"
            >
              <div className="group flex items-center gap-3 px-4 py-3.5 border-b border-[var(--border)] focus-within:border-[var(--accent)] transition-colors duration-200">
                <Search className="w-4 h-4 text-[var(--ink-muted)] group-focus-within:text-[var(--accent)] group-focus-within:scale-110 transition-all duration-200 shrink-0" />
                <input
                  autoFocus
                  value={query}
                  onChange={(e) => setQuery(e.target.value)}
                  placeholder="ابحث عن صندوق، سهم (مثل COMI)، أو مؤشر..."
                  className="search-input-bare w-full bg-transparent border-0 text-[15px] text-[var(--ink)] placeholder:text-[var(--ink-muted)]"
                />
                {query && (
                  <button
                    type="button"
                    onClick={() => setQuery('')}
                    aria-label="مسح البحث"
                    className="p-1 rounded-md text-[var(--ink-muted)] hover:text-[var(--ink)] hover:bg-[var(--surface-subtle)] cursor-pointer transition-colors"
                  >
                    <X className="w-3.5 h-3.5" />
                  </button>
                )}
                <button
                  type="button"
                  onClick={() => setCmdOpen(false)}
                  className="text-[11px] font-bold px-2 py-0.5 rounded-md bg-[var(--surface-subtle)] text-[var(--ink-muted)] hover:text-[var(--ink)] cursor-pointer transition-colors"
                >
                  ESC
                </button>
              </div>
              <div className="max-h-80 overflow-y-auto p-3 flex flex-col gap-3">
                {searching && <p className="text-[13px] text-[var(--ink-muted)] px-2">جاري البحث...</p>}
                {!searching && query.trim() && !results.funds.length && !results.stocks.length && !results.indices.length && (
                  <p className="text-[13px] text-[var(--ink-muted)] px-2">لا توجد نتائج مطابقة.</p>
                )}
                {results.funds.length > 0 && (
                  <div>
                    <div className="text-[11.5px] font-bold text-[var(--ink-muted)] px-2 mb-1">الصناديق</div>
                    {results.funds.map((f) => (
                      <button
                        key={f.id}
                        type="button"
                        onClick={() => navigateFromSearch(`/markets/funds/${f.slug}`)}
                        className="w-full text-start px-3 py-2 rounded-xl hover:bg-[var(--surface-subtle)] flex items-center justify-between text-[13.5px] cursor-pointer"
                      >
                        <span className="font-semibold">{f.nameAr}</span>
                        {f.return1Y != null && (
                          <span className="num-ltr font-bold text-[var(--good)]">+{f.return1Y.toFixed(1)}%</span>
                        )}
                      </button>
                    ))}
                  </div>
                )}
                {results.stocks.length > 0 && (
                  <div>
                    <div className="text-[11.5px] font-bold text-[var(--ink-muted)] px-2 mb-1">الأسهم</div>
                    {results.stocks.map((s) => (
                      <button
                        key={s.id}
                        type="button"
                        onClick={() => navigateFromSearch(`/markets/stocks/${s.ticker}`)}
                        className="w-full text-start px-3 py-2 rounded-xl hover:bg-[var(--surface-subtle)] flex items-center justify-between text-[13.5px] cursor-pointer"
                      >
                        <span className="font-semibold">{s.nameAr || s.nameEn}</span>
                        <span className="num-ltr text-[12px] font-bold text-[var(--ink-muted)]">{s.ticker}</span>
                      </button>
                    ))}
                  </div>
                )}
                {results.indices.length > 0 && (
                  <div>
                    <div className="text-[11.5px] font-bold text-[var(--ink-muted)] px-2 mb-1">المؤشرات</div>
                    {results.indices.map((i) => (
                      <button
                        key={i.id}
                        type="button"
                        onClick={() => navigateFromSearch(`/markets/indices/${i.code}`)}
                        className="w-full text-start px-3 py-2 rounded-xl hover:bg-[var(--surface-subtle)] flex items-center justify-between text-[13.5px] cursor-pointer"
                      >
                        <span className="font-semibold">{i.nameAr}</span>
                        <span className="num-ltr text-[12px] font-bold text-[var(--accent)]">{i.code}</span>
                      </button>
                    ))}
                  </div>
                )}
              </div>
            </motion.div>
          </motion.div>
        )}
      </AnimatePresence>

      {/* Main Content with 60fps Route Transition */}
      <motion.main
        key={pathname}
        initial={{ opacity: 0, y: 8 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.26, ease: [0.2, 0.8, 0.2, 1] }}
        className="flex-1"
      >
        {children}
      </motion.main>

      {!isFullScreenRoute && (
        <footer className="no-print border-t border-[var(--border)] bg-[var(--surface)] py-12 mt-16">
          <div className="max-w-[1240px] mx-auto px-4 sm:px-6 grid grid-cols-1 md:grid-cols-3 gap-8 pb-8 border-b border-[var(--border)]">
            <div>
              <BrandMark />
              <p className="mt-3 text-[13.5px] text-[var(--ink-secondary)] max-w-sm leading-relaxed">
                مساعدك الاقتصادي الشخصي للسوق المصري: تخطيط الميزانية والطوارئ، قرارات الكاش والتقسيط والعقار، وأفضل الصناديق الشرعية.
              </p>
            </div>
            <div className="flex flex-col gap-2 text-[13.5px]">
              <strong className="text-[var(--ink)] mb-1">المساعد والأكاديمية</strong>
              <Link href="/assistant" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">المساعد الاقتصادي الشامل</Link>
              <Link href="/learn" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">أكاديمية ميزان (6 مسارات)</Link>
              <Link href="/tools" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">حاسبة التطهير والمعايير الشرعية</Link>
            </div>
            <div className="flex flex-col gap-2 text-[13.5px]">
              <strong className="text-[var(--ink)] mb-1">الأسواق المصرية</strong>
              <Link href="/markets?tab=funds" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">الصناديق الاستثمارية</Link>
              <Link href="/markets?tab=stocks" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">الأسهم والقيمة العادلة</Link>
              <Link href="/markets?tab=indices" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">المؤشرات الرسمية</Link>
            </div>
          </div>
          <div className="max-w-[1240px] mx-auto px-4 sm:px-6 pt-6 flex flex-wrap justify-between gap-2 text-[12px] text-[var(--ink-muted)]">
            <span>© 2026 ميزان — المساعد الاقتصادي المصري</span>
            <span>البيانات والأرقام تعليمية استرشادية وليست توصية استثمارية أو فتوى ملزمة</span>
          </div>
        </footer>
      )}
      <MobileBottomNav />
    </div>
    </MotionConfig>
  );
}
