'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { AnimatePresence, motion } from 'framer-motion';
import { ArrowRight, KeyRound, Mail, Phone, ShieldCheck } from 'lucide-react';
import { apiFetch } from '@/lib/api';
import { BrandMark } from '@/components/BrandMark';
import {
  MEEZAN_SPRING,
  MorphActionButton,
  type MorphButtonState,
} from '@/components/motion/MeezanMotion';
import { PasswordStrengthInput } from '@/components/auth/PasswordStrengthInput';

type ResetStep = 'request' | 'otp' | 'reset';

export default function ForgotPasswordPage() {
  const router = useRouter();
  const [step, setStep] = useState<ResetStep>('request');
  const [channel, setChannel] = useState<'email' | 'phone'>('email');
  const [identifier, setIdentifier] = useState('');
  const [code, setCode] = useState('');
  const [resetToken, setResetToken] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [btnState, setBtnState] = useState<MorphButtonState>('idle');

  const handleRequestOtp = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setNotice('');
    setBtnState('loading');
    try {
      const res = await apiFetch<{
        message: string;
        delivered: boolean;
        devPreviewCode?: string | null;
      }>('/api/auth/password/forgot', {
        method: 'POST',
        body: JSON.stringify({ channel, identifier }),
      });
      setNotice(
        res.devPreviewCode
          ? `${res.message} (رمز التطوير: ${res.devPreviewCode})`
          : res.message
      );
      setBtnState('idle');
      setStep('otp');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر إرسال رمز الاستعادة.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  const handleVerifyOtp = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setBtnState('loading');
    try {
      const res = await apiFetch<{ resetToken: string }>('/api/auth/password/verify-otp', {
        method: 'POST',
        body: JSON.stringify({ channel, identifier, code }),
      });
      setResetToken(res.resetToken);
      setBtnState('idle');
      setStep('reset');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'رمز التحقق غير صحيح.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  const handleResetPassword = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setBtnState('loading');
    try {
      await apiFetch('/api/auth/password/reset', {
        method: 'POST',
        body: JSON.stringify({ resetToken, newPassword }),
      });
      setBtnState('success');
      setTimeout(() => router.push('/login'), 900);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر تحديث كلمة المرور.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  return (
    <div className="relative min-h-[calc(100vh-120px)] flex items-center justify-center px-4 py-10 overflow-hidden">
      <motion.div
        initial={{ opacity: 0, y: 18, scale: 0.98 }}
        animate={{ opacity: 1, y: 0, scale: 1 }}
        transition={MEEZAN_SPRING}
        className="relative w-full max-w-[440px] rounded-3xl bg-[var(--surface)]/95 backdrop-blur-xl border border-[var(--border)] p-6 sm:p-8 shadow-[0_20px_60px_rgba(12,27,42,0.12)]"
      >
        <div className="flex items-center justify-between gap-3 mb-5">
          <BrandMark />
          <span className="text-[12px] font-bold text-[var(--accent)]">استعادة الحساب</span>
        </div>

        <h1 className="text-[22px] font-extrabold m-0 mb-1.5">نسيت كلمة المرور؟</h1>
        <p className="text-[13.5px] text-[var(--ink-secondary)] m-0 mb-5">
          استعد حسابك برمز تحقق سريع (OTP) عبر البريد الإلكتروني أو رقم الهاتف.
        </p>

        {error && (
          <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--bad-soft)] text-[var(--bad)] text-[13px] font-semibold">
            {error}
          </div>
        )}
        {notice && (
          <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--good-soft)] text-[var(--good)] text-[13px] font-semibold">
            {notice}
          </div>
        )}

        <AnimatePresence mode="wait">
          {step === 'request' && (
            <motion.form
              key="step-request"
              initial={{ opacity: 0, x: 10 }}
              animate={{ opacity: 1, x: 0 }}
              exit={{ opacity: 0, x: -10 }}
              onSubmit={handleRequestOtp}
              className="flex flex-col gap-4"
            >
              <div className="grid grid-cols-2 gap-2 p-1 rounded-2xl bg-[var(--surface-subtle)]">
                <button
                  type="button"
                  onClick={() => {
                    setChannel('email');
                    setIdentifier('');
                  }}
                  className={`py-2 rounded-xl text-[13px] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer transition-colors ${
                    channel === 'email'
                      ? 'bg-[var(--surface)] text-[var(--ink)] shadow-sm'
                      : 'text-[var(--ink-muted)]'
                  }`}
                >
                  <Mail className="w-3.5 h-3.5" />
                  <span>البريد الإلكتروني</span>
                </button>
                <button
                  type="button"
                  onClick={() => {
                    setChannel('phone');
                    setIdentifier('');
                  }}
                  className={`py-2 rounded-xl text-[13px] font-bold inline-flex items-center justify-center gap-1.5 cursor-pointer transition-colors ${
                    channel === 'phone'
                      ? 'bg-[var(--surface)] text-[var(--ink)] shadow-sm'
                      : 'text-[var(--ink-muted)]'
                  }`}
                >
                  <Phone className="w-3.5 h-3.5" />
                  <span>رقم الهاتف (OTP)</span>
                </button>
              </div>

              <div>
                <label htmlFor="forgot-id" className="block text-[13px] font-bold mb-1.5">
                  {channel === 'email' ? 'البريد الإلكتروني' : 'رقم الهاتف المسجل'}
                </label>
                <input
                  id="forgot-id"
                  type={channel === 'email' ? 'email' : 'tel'}
                  required
                  value={identifier}
                  onChange={(e) => setIdentifier(e.target.value)}
                  placeholder={channel === 'email' ? 'name@example.com' : '+2010XXXXXXXX'}
                  className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14px] focus:outline-none focus:border-[var(--accent)]"
                />
              </div>

              <MorphActionButton
                state={btnState}
                idleLabel="إرسال رمز التحقق"
                loadingLabel="جاري الإرسال..."
                icon={<KeyRound className="w-4 h-4" />}
              />
            </motion.form>
          )}

          {step === 'otp' && (
            <motion.form
              key="step-otp"
              initial={{ opacity: 0, x: 10 }}
              animate={{ opacity: 1, x: 0 }}
              exit={{ opacity: 0, x: -10 }}
              onSubmit={handleVerifyOtp}
              className="flex flex-col gap-4"
            >
              <div>
                <label htmlFor="forgot-otp" className="block text-[13px] font-bold mb-1.5">
                  أدخل رمز التحقق (6 أرقام)
                </label>
                <input
                  id="forgot-otp"
                  type="text"
                  inputMode="numeric"
                  maxLength={6}
                  required
                  value={code}
                  onChange={(e) => setCode(e.target.value.replace(/\D/g, ''))}
                  placeholder="000000"
                  className="num-ltr text-center tracking-[0.4em] text-lg font-extrabold w-full px-3.5 py-3 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] focus:outline-none focus:border-[var(--accent)]"
                />
              </div>

              <MorphActionButton
                state={btnState}
                idleLabel="تأكيد الرمز"
                loadingLabel="جاري التحقق..."
                icon={<ShieldCheck className="w-4 h-4" />}
              />

              <button
                type="button"
                onClick={() => setStep('request')}
                className="text-[12.5px] font-bold text-[var(--ink-muted)] hover:text-[var(--ink)] inline-flex items-center justify-center gap-1 cursor-pointer"
              >
                <ArrowRight className="w-3.5 h-3.5" />
                <span>تغيير البريد أو الهاتف</span>
              </button>
            </motion.form>
          )}

          {step === 'reset' && (
            <motion.form
              key="step-reset"
              initial={{ opacity: 0, x: 10 }}
              animate={{ opacity: 1, x: 0 }}
              exit={{ opacity: 0, x: -10 }}
              onSubmit={handleResetPassword}
              className="flex flex-col gap-4"
            >
              <PasswordStrengthInput
                id="forgot-new-pw"
                label="كلمة المرور الجديدة"
                value={newPassword}
                onChange={setNewPassword}
                showStrength
                verified={btnState === 'success'}
                autoComplete="new-password"
              />

              <MorphActionButton
                state={btnState}
                idleLabel="حفظ كلمة المرور الجديدة"
                loadingLabel="جاري الحفظ..."
                successLabel="تم تغيير كلمة المرور"
                icon={<ShieldCheck className="w-4 h-4" />}
              />
            </motion.form>
          )}
        </AnimatePresence>

        <p className="mt-5 text-[13.5px] text-center text-[var(--ink-secondary)]">
          تذكرت كلمة المرور؟{' '}
          <Link href="/login" className="font-bold text-[var(--accent)] hover:underline">
            العودة لتسجيل الدخول
          </Link>
        </p>
      </motion.div>
    </div>
  );
}
