'use client';

import React, { useEffect, useState } from 'react';
import { motion } from 'framer-motion';
import { API_BASE, apiFetch, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import { SNAPPY_SPRING } from '@/components/motion/MeezanMotion';

interface ProviderStatus {
  provider: string;
  configured: boolean;
}

const PROVIDERS = [
  {
    id: 'google',
    label: 'Google',
    icon: (
      <svg viewBox="0 0 24 24" className="w-4 h-4" aria-hidden="true">
        <path
          fill="#4285F4"
          d="M23.745 12.27c0-.7-.06-1.4-.19-2.07H12v4.51h6.6c-.29 1.52-1.14 2.82-2.4 3.68v3.05h3.88c2.27-2.09 3.665-5.17 3.665-9.17Z"
        />
        <path
          fill="#34A853"
          d="M12 24c3.24 0 5.95-1.08 7.93-2.91l-3.88-3.05c-1.08.72-2.45 1.16-4.05 1.16-3.12 0-5.77-2.11-6.72-4.96H1.29v3.14C3.26 21.3 7.31 24 12 24Z"
        />
        <path
          fill="#FBBC05"
          d="M5.28 14.24c-.24-.72-.38-1.49-.38-2.24s.14-1.52.38-2.24V6.62H1.29C.47 8.24 0 10.06 0 12s.47 3.76 1.29 5.38l3.99-3.14Z"
        />
        <path
          fill="#EA4335"
          d="M12 4.75c1.77 0 3.35.61 4.6 1.8l3.42-3.42C17.95 1.19 15.24 0 12 0 7.31 0 3.26 2.7 1.29 6.62l3.99 3.14c.95-2.85 3.6-4.96 6.72-4.96Z"
        />
      </svg>
    ),
  },
  {
    id: 'facebook',
    label: 'Facebook',
    icon: (
      <svg viewBox="0 0 24 24" className="w-4 h-4 fill-[#1877F2]" aria-hidden="true">
        <path d="M24 12.073c0-6.627-5.373-12-12-12s-12 5.373-12 12c0 5.99 4.388 10.954 10.125 11.854v-8.385H7.078v-3.47h3.047V9.43c0-3.007 1.792-4.669 4.533-4.669 1.312 0 2.686.235 2.686.235v2.953H15.83c-1.491 0-1.956.925-1.956 1.874v2.25h3.328l-.532 3.47h-2.796v8.385C19.612 23.027 24 18.062 24 12.073Z" />
      </svg>
    ),
  },
  {
    id: 'twitter',
    label: 'X / Twitter',
    icon: (
      <svg viewBox="0 0 24 24" className="w-4 h-4 fill-current" aria-hidden="true">
        <path d="M18.244 2.25h3.308l-7.227 8.26 8.502 11.24H16.17l-5.214-6.817L4.99 21.75H1.68l7.73-8.835L1.254 2.25H8.08l4.713 6.231Zm-1.161 17.52h1.833L7.084 4.126H5.117Z" />
      </svg>
    ),
  },
] as const;

export function OAuthButtons({ onNotice }: { onNotice?: (msg: string) => void }) {
  const [availability, setAvailability] = useState<Record<string, boolean>>({});
  const [busyProvider, setBusyProvider] = useState<string | null>(null);

  useEffect(() => {
    let active = true;
    apiFetch<PaginatedOrList<ProviderStatus>>('/api/auth/oauth/providers')
      .then((res) => {
        if (!active) return;
        const list = unwrapPaginationItems<ProviderStatus>(res);
        if (list.length === 0) return;
        const map: Record<string, boolean> = {};
        for (const p of list) map[p.provider.toLowerCase()] = p.configured;
        setAvailability(map);
      })
      .catch(() => {
        // Ignore; start endpoint returns clean 503 message if unconfigured.
      });
    return () => {
      active = false;
    };
  }, []);

  const handleOAuth = async (provider: string, label: string) => {
    if (availability[provider] === false) {
      onNotice?.(`تسجيل الدخول عبر ${label} غير مفعّل بعد على الخادم (يتطلب إضافة بيانات التطبيق في إعدادات الخادم).`);
      return;
    }

    setBusyProvider(provider);
    try {
      const returnUrl = `${window.location.origin}/auth/callback`;
      const startUrl = `${API_BASE}/api/auth/oauth/${provider}/start?returnUrl=${encodeURIComponent(returnUrl)}`;
      window.location.href = startUrl;
    } catch {
      onNotice?.(`تعذر بدء تسجيل الدخول عبر ${label}.`);
      setBusyProvider(null);
    }
  };

  return (
    <div className="mt-5">
      <div className="relative flex items-center justify-center my-4">
        <div className="border-t border-[var(--border)] w-full" />
        <span className="px-3 text-[12px] font-semibold text-[var(--ink-muted)] bg-[var(--surface)] whitespace-nowrap">
          أو المتابعة السريعة عبر
        </span>
      </div>

      <div className="grid grid-cols-3 gap-2.5">
        {PROVIDERS.map((p) => {
          const isBusy = busyProvider === p.id;
          return (
            <motion.button
              key={p.id}
              type="button"
              disabled={busyProvider !== null}
              onClick={() => handleOAuth(p.id, p.label)}
              whileHover={{ y: -2, transition: SNAPPY_SPRING }}
              whileTap={{ scale: 0.96, transition: SNAPPY_SPRING }}
              className="h-11 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] hover:border-[var(--accent)]/60 hover:bg-[var(--surface-subtle)] text-[var(--ink)] text-[12.5px] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer transition-colors disabled:opacity-60"
            >
              {p.icon}
              <span className="hidden sm:inline">{isBusy ? '...' : p.label}</span>
            </motion.button>
          );
        })}
      </div>
    </div>
  );
}
