'use client';

import React, { useEffect, useState } from 'react';
import { usePathname, useRouter } from 'next/navigation';
import { MotionConfig, motion } from 'framer-motion';
import { MobileBottomNav } from './MobileBottomNav';
import { DesktopHeader } from './shell/DesktopHeader';
import { DesktopFooter } from './shell/DesktopFooter';
import { MobileAppHeader } from './shell/MobileAppHeader';
import { CommandSearchModal } from './shell/CommandSearchModal';
import { useAuth } from '@/context/AuthContext';

export function AppShell({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const router = useRouter();
  const { user, isAdmin, logout } = useAuth();

  const [theme, setTheme] = useState<'light' | 'dark'>('light');
  const [cmdOpen, setCmdOpen] = useState(false);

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
      }
    };
    window.addEventListener('keydown', onKey);
    return () => window.removeEventListener('keydown', onKey);
  }, []);

  const toggleTheme = () => {
    const next = theme === 'dark' ? 'light' : 'dark';
    setTheme(next);
    document.documentElement.setAttribute('data-theme', next);
    localStorage.setItem('meezan_theme', next);
  };

  return (
    <MotionConfig reducedMotion="user">
      <div className="min-h-screen flex flex-col pb-24 lg:pb-0">
        {!isFullScreenRoute && (
          <>
            <DesktopHeader
              pathname={pathname}
              user={user}
              isAdmin={isAdmin}
              theme={theme}
              onToggleTheme={toggleTheme}
              onOpenSearch={() => setCmdOpen(true)}
              onLogout={logout}
            />
            <MobileAppHeader
              pathname={pathname}
              theme={theme}
              onToggleTheme={toggleTheme}
              onOpenSearch={() => setCmdOpen(true)}
            />
          </>
        )}

        <CommandSearchModal
          open={cmdOpen}
          onClose={() => setCmdOpen(false)}
          onNavigate={(href) => router.push(href)}
        />

        <motion.main
          key={pathname}
          initial={{ opacity: 0, y: 8 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ duration: 0.24, ease: [0.2, 0.8, 0.2, 1] }}
          className="flex-1"
        >
          {children}
        </motion.main>

        {!isFullScreenRoute && <DesktopFooter />}
        <MobileBottomNav />
      </div>
    </MotionConfig>
  );
}
