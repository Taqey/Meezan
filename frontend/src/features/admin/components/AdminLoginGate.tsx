'use client';

import React, { useState } from 'react';
import { Lock, ShieldAlert } from 'lucide-react';
import { BrandLogo } from '@/components/ui/BrandLogo';
import { Spinner } from '@/components/ui/Spinner';
import type { AdminRoleName } from '../api/adminTypes';

export interface AdminLoginGateProps {
  loading: boolean;
  error: string | null;
  onLogin: (email: string, password: string) => Promise<void>;
  onDemoPreview?: (role?: AdminRoleName) => void;
}

const IS_DEV = process.env.NODE_ENV !== 'production';

export function AdminLoginGate({
  loading,
  error,
  onLogin,
  onDemoPreview,
}: AdminLoginGateProps) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');

  async function handleSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    if (!email.trim() || !password) return;
    await onLogin(email, password);
  }

  return (
    <div
      dir="rtl"
      className="min-h-screen bg-[#06281E] flex items-center justify-center p-4 sm:p-6"
    >
      <div className="w-full max-w-md rounded-3xl bg-white p-6 sm:p-8 shadow-2xl border border-slate-200/80">
        <div className="flex items-center justify-between mb-6">
          <div className="flex items-center gap-3">
            <div className="h-11 w-11 rounded-2xl bg-[#06281E] text-[#10B981] flex items-center justify-center">
              <BrandLogo size={22} />
            </div>
            <div>
              <h1 className="text-xl font-bold text-[#06150F]">لوحة إدارة ميزان</h1>
              <p className="text-xs text-slate-500">بوابة الفريق الداخلي — دخول بصلاحيات الدور</p>
            </div>
          </div>
          <span className="inline-flex items-center gap-1 rounded-full bg-emerald-50 px-2.5 py-1 text-xs font-semibold text-emerald-700">
            <Lock className="h-3.5 w-3.5" />
            آمن
          </span>
        </div>

        {error ? (
          <div
            role="alert"
            className="mb-5 flex items-start gap-2.5 rounded-2xl border border-[#FF5B47]/30 bg-[#FF5B47]/10 p-3.5 text-sm text-[#9A1B0E]"
          >
            <ShieldAlert className="h-4 w-4 shrink-0 mt-0.5 text-[#FF5B47]" />
            <div className="break-words leading-relaxed">{error}</div>
          </div>
        ) : null}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label
              htmlFor="admin-email"
              className="block text-sm font-semibold text-slate-700 mb-1.5"
            >
              البريد الإلكتروني
            </label>
            <input
              id="admin-email"
              type="email"
              required
              autoComplete="email"
              dir="ltr"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="admin@meezan.eg"
              className="w-full min-h-[46px] rounded-xl border border-slate-300 bg-slate-50 px-3.5 text-sm text-slate-900 placeholder:text-slate-600 focus:border-[#10B981] focus:bg-white focus:outline-none"
            />
          </div>

          <div>
            <label
              htmlFor="admin-password"
              className="block text-sm font-semibold text-slate-700 mb-1.5"
            >
              كلمة المرور
            </label>
            <input
              id="admin-password"
              type="password"
              required
              autoComplete="current-password"
              dir="ltr"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              placeholder="••••••••"
              className="w-full min-h-[46px] rounded-xl border border-slate-300 bg-slate-50 px-3.5 text-sm text-slate-900 placeholder:text-slate-600 focus:border-[#10B981] focus:bg-white focus:outline-none"
            />
          </div>

          <button
            type="submit"
            disabled={loading}
            className="w-full min-h-[48px] rounded-xl bg-[#10B981] hover:bg-[#059669] disabled:opacity-60 text-[#06150F] font-bold text-sm transition-colors flex items-center justify-center gap-2 cursor-pointer"
          >
            {loading ? <Spinner size={20} /> : null}
            <span>{loading ? 'جاري التحقق...' : 'دخول لوحة الإدارة'}</span>
          </button>
        </form>

        {IS_DEV && onDemoPreview ? (
          <div className="mt-6 pt-5 border-t border-slate-200">
            <p className="text-xs text-slate-500 mb-2.5 text-center">
              وضع التطوير: معاينة تكيف اللوحة حسب الأدوار الخمسة
            </p>
            <button
              type="button"
              onClick={() => onDemoPreview('SuperAdmin')}
              className="w-full min-h-[44px] rounded-xl border border-slate-300 bg-slate-50 hover:bg-slate-100 text-slate-800 text-xs font-semibold transition-colors cursor-pointer"
            >
              فتح المعاينة التفاعلية للأدوار (Dev Preview)
            </button>
          </div>
        ) : null}
      </div>
    </div>
  );
}
