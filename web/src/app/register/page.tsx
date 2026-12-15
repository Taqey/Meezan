'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { motion } from 'framer-motion';
import { Mail, Phone, ShieldCheck, User, UserPlus } from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { BrandMark } from '@/components/BrandMark';
import {
  MEEZAN_SPRING,
  MorphActionButton,
  StaggerGroup,
  StaggerItem,
  type MorphButtonState,
} from '@/components/motion/MeezanMotion';
import { PasswordStrengthInput } from '@/components/auth/PasswordStrengthInput';
import { OAuthButtons } from '@/components/auth/OAuthButtons';

export default function RegisterPage() {
  const { register } = useAuth();
  const router = useRouter();
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [phoneNumber, setPhoneNumber] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [btnState, setBtnState] = useState<MorphButtonState>('idle');

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setBtnState('loading');
    try {
      await register(email, password, fullName, phoneNumber);
      setBtnState('success');
      setTimeout(() => router.push('/assistant'), 650);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر إنشاء الحساب.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  return (
    <div className="relative min-h-[calc(100vh-120px)] flex items-center justify-center px-4 py-10 overflow-hidden">
      <div
        aria-hidden="true"
        className="pointer-events-none absolute -top-24 right-1/2 translate-x-1/2 w-[480px] h-[480px] rounded-full bg-[var(--accent)]/10 blur-3xl"
      />

      <motion.div
        initial={{ opacity: 0, y: 18, scale: 0.98 }}
        animate={{ opacity: 1, y: 0, scale: 1 }}
        transition={MEEZAN_SPRING}
        className="relative w-full max-w-[460px] rounded-3xl bg-[var(--surface)]/95 backdrop-blur-xl border border-[var(--border)] p-6 sm:p-8 shadow-[0_20px_60px_rgba(12,27,42,0.12)]"
      >
        <div className="flex items-center justify-between gap-3 mb-5">
          <BrandMark />
          <span className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[11.5px] font-bold">
            <ShieldCheck className="w-3.5 h-3.5" />
            <span>حساب مجاني</span>
          </span>
        </div>

        <h1 className="text-[22px] sm:text-2xl font-extrabold m-0 mb-1.5">إنشاء حساب في ميزان</h1>
        <p className="text-[13.5px] text-[var(--ink-secondary)] m-0 mb-6">
          احفظ خطتك المالية، وتابع محفظتك، وفعّل المصادقة الثنائية لحماية حسابك.
        </p>

        {error && (
          <motion.div
            initial={{ opacity: 0, y: -6 }}
            animate={{ opacity: 1, y: 0 }}
            className="mb-4 px-4 py-3 rounded-xl bg-[var(--bad-soft)] border border-[var(--bad)]/25 text-[var(--bad)] text-[13px] font-semibold"
          >
            {error}
          </motion.div>
        )}

        <form onSubmit={onSubmit}>
          <StaggerGroup className="flex flex-col gap-4">
            <StaggerItem>
              <label htmlFor="reg-name" className="text-[13px] font-bold mb-1.5 flex items-center gap-1.5">
                <User className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
                <span>الاسم الكامل</span>
              </label>
              <input
                id="reg-name"
                type="text"
                required
                autoComplete="name"
                value={fullName}
                onChange={(e) => setFullName(e.target.value)}
                placeholder="مثال: أحمد محمد"
                className="w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14px] focus:outline-none focus:border-[var(--accent)] transition-colors"
              />
            </StaggerItem>

            <StaggerItem>
              <label htmlFor="reg-email" className="text-[13px] font-bold mb-1.5 flex items-center gap-1.5">
                <Mail className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
                <span>البريد الإلكتروني</span>
              </label>
              <input
                id="reg-email"
                type="email"
                required
                autoComplete="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                placeholder="name@example.com"
                className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14px] focus:outline-none focus:border-[var(--accent)] transition-colors"
              />
            </StaggerItem>

            <StaggerItem>
              <label htmlFor="reg-phone" className="text-[13px] font-bold mb-1.5 flex items-center justify-between">
                <span className="inline-flex items-center gap-1.5">
                  <Phone className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
                  <span>رقم الهاتف (اختياري لاستعادة الحساب بـ OTP)</span>
                </span>
              </label>
              <input
                id="reg-phone"
                type="tel"
                autoComplete="tel"
                value={phoneNumber}
                onChange={(e) => setPhoneNumber(e.target.value)}
                placeholder="+2010XXXXXXXX"
                className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14px] focus:outline-none focus:border-[var(--accent)] transition-colors"
              />
            </StaggerItem>

            <StaggerItem>
              <PasswordStrengthInput
                id="reg-pass"
                label="كلمة المرور"
                value={password}
                onChange={setPassword}
                showStrength
                verified={btnState === 'success'}
                autoComplete="new-password"
              />
            </StaggerItem>

            <StaggerItem className="pt-1">
              <MorphActionButton
                state={btnState}
                idleLabel="إنشاء الحساب"
                loadingLabel="جاري إنشاء الحساب..."
                successLabel="تم إنشاء حسابك"
                icon={<UserPlus className="w-4 h-4" />}
              />
            </StaggerItem>
          </StaggerGroup>
        </form>

        <OAuthButtons onNotice={(msg) => setError(msg)} />

        <p className="mt-5 text-[13.5px] text-center text-[var(--ink-secondary)]">
          لديك حساب بالفعل؟{' '}
          <Link href="/login" className="font-bold text-[var(--accent)] hover:underline">
            سجّل الدخول
          </Link>
        </p>
      </motion.div>
    </div>
  );
}
