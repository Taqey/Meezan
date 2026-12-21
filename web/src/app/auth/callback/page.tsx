'use client';

import React, { useEffect, useState } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import Link from 'next/link';
import { Loader2, ShieldAlert } from 'lucide-react';
import { AuthAmbientCard } from '@/components/motion/MeezanMotion';
import { apiFetch, type AuthUser } from '@/lib/api';
import { useAuth } from '@/context/AuthContext';

export default function OAuthCallbackPage() {
  const searchParams = useSearchParams();
  const router = useRouter();
  const { setSession } = useAuth();
  const [error, setError] = useState('');

  useEffect(() => {
    const code = searchParams.get('code');
    if (!code) {
      setError('رمز المصادقة مفقود أو انتهت صلاحيته.');
      return;
    }

    (async () => {
      try {
        const session = await apiFetch<{
          accessToken: string;
          refreshToken: string;
          user: AuthUser;
        }>('/api/auth/oauth/exchange', {
          method: 'POST',
          body: JSON.stringify({ code }),
        });
        const user = setSession(session);
        router.replace(user.roles?.includes('Admin') ? '/admin' : '/assistant');
      } catch (err) {
        setError(err instanceof Error ? err.message : 'تعذر إتمام تسجيل الدخول.');
      }
    })();
  }, [searchParams, router, setSession]);

  return (
    <div className="min-h-[60vh] flex items-center justify-center px-4 py-10 overflow-hidden">
      <AuthAmbientCard state={error ? 'error' : 'loading'} maxWidthClass="max-w-sm" className="text-center">
        {error ? (
          <>
            <ShieldAlert className="w-10 h-10 text-[var(--bad)] mx-auto mb-3" />
            <h1 className="text-lg font-extrabold mb-2">تعذر إكمال الدخول</h1>
            <p className="text-[13.5px] text-[var(--ink-secondary)] mb-5">{error}</p>
            <Link
              href="/login"
              className="inline-flex items-center justify-center px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[13.5px] no-underline"
            >
              العودة لتسجيل الدخول
            </Link>
          </>
        ) : (
          <>
            <Loader2 className="w-9 h-9 text-[var(--accent)] animate-spin mx-auto mb-3" />
            <h1 className="text-lg font-extrabold mb-1">جاري تأكيد الحساب...</h1>
            <p className="text-[13px] text-[var(--ink-secondary)] m-0">
              يتم الآن تأمين جلستك وتوجيهك تلقائياً.
            </p>
          </>
        )}
      </AuthAmbientCard>
    </div>
  );
}
