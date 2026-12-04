'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { LogIn } from 'lucide-react';
import { useAuth } from '@/context/AuthContext';

export default function LoginPage() {
  const { login } = useAuth();
  const router = useRouter();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      const user = await login(email, password);
      if (user.roles?.includes('Admin')) {
        router.push('/admin');
      } else {
        router.push('/assistant');
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر تسجيل الدخول.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="max-w-md mx-auto px-4 py-16">
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-7 shadow-sm">
        <h1 className="text-2xl font-extrabold mb-2">تسجيل الدخول إلى ميزان</h1>
        <p className="text-[14px] text-[var(--ink-secondary)] mb-6">
          ادخل بحسابك لحفظ خطتك المالية وإدارة استثماراتك الحالية أو لوحة الإدارة.
        </p>

        {error && (
          <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13.5px] font-semibold">
            {error}
          </div>
        )}

        <form onSubmit={onSubmit} className="flex flex-col gap-4">
          <div>
            <label htmlFor="login-email" className="block text-[13px] font-bold mb-1.5">
              البريد الإلكتروني
            </label>
            <input
              id="login-email"
              type="email"
              required
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="name@example.com"
              className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14px]"
            />
          </div>
          <div>
            <label htmlFor="login-pass" className="block text-[13px] font-bold mb-1.5">
              كلمة المرور
            </label>
            <input
              id="login-pass"
              type="password"
              required
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14px]"
            />
          </div>

          <button
            type="submit"
            disabled={submitting}
            className="mt-2 w-full py-3 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[14.5px] inline-flex items-center justify-center gap-2 cursor-pointer disabled:opacity-50"
          >
            <LogIn className="w-4 h-4" />
            <span>{submitting ? 'جاري الدخول...' : 'دخول'}</span>
          </button>
        </form>

        <p className="mt-5 text-[13.5px] text-center text-[var(--ink-secondary)]">
          مستخدم جديد؟{' '}
          <Link href="/register" className="font-bold text-[var(--accent)]">
            أنشئ حسابك مجاناً
          </Link>
        </p>
      </div>
    </div>
  );
}
