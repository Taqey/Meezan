'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { AnimatePresence, motion } from 'framer-motion';
import { CheckCircle2, Mail, MailCheck, Phone, Send, ShieldCheck, User, UserPlus } from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { apiFetch, formatApiError, type AuthUser } from '@/lib/api';
import { BrandMark } from '@/components/BrandMark';
import {
  AuthAmbientCard,
  MorphActionButton,
  StaggerGroup,
  StaggerItem,
  type MorphButtonState,
} from '@/components/motion/MeezanMotion';
import { PasswordStrengthInput } from '@/components/auth/PasswordStrengthInput';
import { OAuthButtons } from '@/components/auth/OAuthButtons';
import { OtpCodeInput } from '@/components/auth/OtpCodeInput';

export default function RegisterPage() {
  const { register, refreshUser } = useAuth();
  const router = useRouter();
  const [step, setStep] = useState<'form' | 'verify'>('form');
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [phoneNumber, setPhoneNumber] = useState('');
  const [password, setPassword] = useState('');
  const [otpCode, setOtpCode] = useState('');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [resending, setResending] = useState(false);
  const [btnState, setBtnState] = useState<MorphButtonState>('idle');

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setNotice('');
    setBtnState('loading');
    try {
      const user = await register(email, password, fullName, phoneNumber);
      if (user.emailConfirmed === false) {
        setBtnState('idle');
        setNotice(`تم إرسال رمز التحقق المكوّن من 6 أرقام إلى ${user.email}`);
        setStep('verify');
        return;
      }
      setBtnState('success');
      setTimeout(() => router.push('/assistant'), 650);
    } catch (err) {
      setError(formatApiError(err, 'تعذر إنشاء الحساب.'));
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  const handleVerifyEmail = async (submitted?: string) => {
    const code = (submitted ?? otpCode).trim();
    if (code.length < 6) return;
    setError('');
    setBtnState('loading');
    try {
      await apiFetch<AuthUser>('/api/auth/email/verify', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({ code }),
      });
      await refreshUser();
      setNotice('تم توثيق بريدك الإلكتروني بنجاح!');
      setBtnState('success');
      setTimeout(() => router.push('/assistant'), 750);
    } catch (err) {
      setError(formatApiError(err, 'رمز التحقق غير صحيح.'));
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  const handleResend = async () => {
    setError('');
    setNotice('');
    setResending(true);
    try {
      const res = await apiFetch<{
        message: string;
        delivered: boolean;
        devPreviewCode?: string | null;
      }>('/api/auth/email/send-verification', {
        method: 'POST',
        auth: true,
      });
      setNotice(
        res?.devPreviewCode
          ? `${res.message} (رمز التطوير: ${res.devPreviewCode})`
          : res?.message || 'تم إعادة إرسال رمز التحقق.'
      );
    } catch (err) {
      setError(formatApiError(err, 'تعذر إعادة إرسال الرمز.'));
    } finally {
      setResending(false);
    }
  };

  return (
    <div className="relative min-h-[calc(100vh-120px)] flex items-center justify-center px-4 py-10 overflow-hidden">
      <AuthAmbientCard state={btnState} maxWidthClass="max-w-[460px]">
        <div className="flex items-center justify-between gap-3 mb-5">
          <BrandMark />
          <span className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[11.5px] font-bold">
            <ShieldCheck className="w-3.5 h-3.5" />
            <span>{step === 'verify' ? 'تأكيد البريد' : 'حساب مجاني'}</span>
          </span>
        </div>

        <AnimatePresence mode="wait">
          {step === 'form' ? (
            <motion.div
              key="reg-form"
              initial={{ opacity: 0, x: 12 }}
              animate={{ opacity: 1, x: 0 }}
              exit={{ opacity: 0, x: -12 }}
              transition={{ duration: 0.22 }}
            >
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
          ) : (
            <motion.div
              key="reg-verify"
              initial={{ opacity: 0, x: 12 }}
              animate={{ opacity: 1, x: 0 }}
              exit={{ opacity: 0, x: -12 }}
              transition={{ duration: 0.22 }}
              className="space-y-4"
            >
              <div className="text-center">
                <div className="w-12 h-12 rounded-2xl bg-[var(--accent-soft)] text-[var(--accent)] grid place-items-center mx-auto mb-3">
                  <MailCheck className="w-6 h-6" />
                </div>
                <h1 className="text-[22px] font-extrabold m-0 mb-1.5">أكّد بريدك الإلكتروني</h1>
                <p className="text-[13.5px] text-[var(--ink-secondary)] m-0">
                  أدخل الرمز المكون من 6 أرقام المرسل إلى <strong className="num-ltr">{email}</strong>
                </p>
              </div>

              {error && (
                <div className="px-4 py-3 rounded-xl bg-[var(--bad-soft)] border border-[var(--bad)]/25 text-[var(--bad)] text-[13px] font-semibold">
                  {error}
                </div>
              )}
              {notice && (
                <div className="px-4 py-3 rounded-xl bg-[var(--good-soft)] border border-[var(--good)]/25 text-[var(--good)] text-[13px] font-semibold flex items-center gap-2">
                  <CheckCircle2 className="w-4 h-4 shrink-0" />
                  <span>{notice}</span>
                </div>
              )}

              <OtpCodeInput
                value={otpCode}
                onChange={setOtpCode}
                error={btnState === 'error'}
                verified={btnState === 'success'}
                autoFocus
                onComplete={(c) => void handleVerifyEmail(c)}
              />

              <MorphActionButton
                type="button"
                state={btnState}
                disabled={otpCode.length < 6}
                onClick={() => void handleVerifyEmail()}
                idleLabel="تأكيد الحساب والمتابعة"
                loadingLabel="جاري التحقق..."
                successLabel="تم توثيق الحساب"
                icon={<MailCheck className="w-4 h-4" />}
              />

              <div className="flex flex-wrap items-center justify-between gap-2 pt-1 text-[12.5px]">
                <button
                  type="button"
                  disabled={resending}
                  onClick={() => void handleResend()}
                  className="font-bold text-[var(--accent)] hover:underline inline-flex items-center gap-1 cursor-pointer disabled:opacity-60"
                >
                  <Send className="w-3.5 h-3.5" />
                  <span>{resending ? 'جاري الإرسال...' : 'إعادة إرسال الرمز'}</span>
                </button>
                <Link href="/assistant" className="font-semibold text-[var(--ink-muted)] hover:text-[var(--ink)]">
                  تخطي مؤقتاً والمتابعة ←
                </Link>
              </div>
            </motion.div>
          )}
        </AnimatePresence>
      </AuthAmbientCard>
    </div>
  );
}
