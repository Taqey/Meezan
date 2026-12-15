'use client';

import React, { useState } from 'react';
import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { AnimatePresence, motion } from 'framer-motion';
import { KeyRound, LogIn, Mail, Phone, ShieldCheck } from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { apiFetch } from '@/lib/api';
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

export default function LoginPage() {
  const { login, completeTwoFactorLogin } = useAuth();
  const router = useRouter();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [btnState, setBtnState] = useState<MorphButtonState>('idle');

  const [challengeToken, setChallengeToken] = useState<string | null>(null);
  const [hasPhone, setHasPhone] = useState(false);
  const [twoFactorMethod, setTwoFactorMethod] = useState<'totp' | 'email' | 'phone'>('totp');
  const [twoFactorCode, setTwoFactorCode] = useState('');

  const routeAfterAuth = (roles?: string[]) => {
    setTimeout(() => {
      if (roles?.includes('Admin')) {
        router.push('/admin');
      } else {
        router.push('/assistant');
      }
    }, 550);
  };

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setNotice('');
    setBtnState('loading');
    try {
      const res = await login(email, password);
      if (res.requiresTwoFactor) {
        setChallengeToken(res.challengeToken);
        setHasPhone(res.hasPhone);
        setBtnState('idle');
        return;
      }
      setBtnState('success');
      routeAfterAuth(res.user.roles);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر تسجيل الدخول.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  const onVerify2Fa = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!challengeToken) return;
    setError('');
    setBtnState('loading');
    try {
      const user = await completeTwoFactorLogin(challengeToken, twoFactorCode, twoFactorMethod);
      setBtnState('success');
      routeAfterAuth(user.roles);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'رمز التحقق غير صحيح.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  const sendChallengeOtp = async (channel: 'email' | 'phone') => {
    if (!challengeToken) return;
    setError('');
    setNotice('');
    try {
      const res = await apiFetch<{ delivered: boolean; devPreviewCode?: string | null }>(
        '/api/auth/2fa/send-login-otp',
        {
          method: 'POST',
          body: JSON.stringify({ challengeToken, channel }),
        }
      );
      setTwoFactorMethod(channel);
      if (res.devPreviewCode) {
        setNotice(`رمز التحقق التجريبي (وضع التطوير): ${res.devPreviewCode}`);
      } else {
        setNotice(
          channel === 'phone'
            ? 'تم إرسال رمز التحقق إلى هاتفك.'
            : 'تم إرسال رمز التحقق إلى بريدك الإلكتروني.'
        );
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر إرسال رمز التحقق.');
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
        className="relative w-full max-w-[440px] rounded-3xl bg-[var(--surface)]/95 backdrop-blur-xl border border-[var(--border)] p-6 sm:p-8 shadow-[0_20px_60px_rgba(12,27,42,0.12)]"
      >
        <div className="flex items-center justify-between gap-3 mb-5">
          <BrandMark />
          <span className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full bg-[var(--surface-subtle)] text-[var(--ink-secondary)] text-[11.5px] font-bold">
            <ShieldCheck className="w-3.5 h-3.5 text-[var(--accent)]" />
            <span>دخول آمن</span>
          </span>
        </div>

        <AnimatePresence mode="wait">
          {!challengeToken ? (
            <motion.div
              key="password-step"
              initial={{ opacity: 0, x: 10 }}
              animate={{ opacity: 1, x: 0 }}
              exit={{ opacity: 0, x: -10 }}
              transition={{ duration: 0.2 }}
            >
              <h1 className="text-[22px] sm:text-2xl font-extrabold m-0 mb-1.5">تسجيل الدخول إلى ميزان</h1>
              <p className="text-[13.5px] text-[var(--ink-secondary)] m-0 mb-6">
                ادخل بحسابك لحفظ خطتك المالية ومتابعة استثماراتك أو لوحة الإدارة.
              </p>

              {error && (
                <div className="mb-4 px-4 py-3 rounded-xl bg-[var(--bad-soft)] border border-[var(--bad)]/25 text-[var(--bad)] text-[13px] font-semibold">
                  {error}
                </div>
              )}

              <form onSubmit={onSubmit}>
                <StaggerGroup className="flex flex-col gap-4">
                  <StaggerItem>
                    <label htmlFor="login-email" className="text-[13px] font-bold mb-1.5 flex items-center gap-1.5">
                      <Mail className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
                      <span>البريد الإلكتروني</span>
                    </label>
                    <input
                      id="login-email"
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
                    <PasswordStrengthInput
                      id="login-pass"
                      label="كلمة المرور"
                      value={password}
                      onChange={setPassword}
                      showStrength={false}
                      verified={btnState === 'success'}
                      autoComplete="current-password"
                    />
                    <div className="mt-1.5 flex justify-end">
                      <Link
                        href="/forgot-password"
                        className="text-[12.5px] font-bold text-[var(--accent)] hover:underline"
                      >
                        نسيت كلمة المرور؟
                      </Link>
                    </div>
                  </StaggerItem>

                  <StaggerItem className="pt-1">
                    <MorphActionButton
                      state={btnState}
                      idleLabel="تسجيل الدخول"
                      loadingLabel="جاري التحقق..."
                      successLabel="تم تسجيل الدخول"
                      icon={<LogIn className="w-4 h-4" />}
                    />
                  </StaggerItem>
                </StaggerGroup>
              </form>

              <OAuthButtons onNotice={(msg) => setError(msg)} />

              <p className="mt-5 text-[13.5px] text-center text-[var(--ink-secondary)]">
                مستخدم جديد؟{' '}
                <Link href="/register" className="font-bold text-[var(--accent)] hover:underline">
                  أنشئ حسابك مجاناً
                </Link>
              </p>
            </motion.div>
          ) : (
            <motion.div
              key="2fa-step"
              initial={{ opacity: 0, x: -10 }}
              animate={{ opacity: 1, x: 0 }}
              exit={{ opacity: 0, x: 10 }}
              transition={{ duration: 0.22 }}
            >
              <div className="w-12 h-12 rounded-2xl bg-[var(--accent-soft)] text-[var(--accent)] flex items-center justify-center mb-4">
                <KeyRound className="w-6 h-6" />
              </div>
              <h1 className="text-xl font-extrabold m-0 mb-1.5">التحقق الثنائي (2FA)</h1>
              <p className="text-[13.5px] text-[var(--ink-secondary)] m-0 mb-5">
                أدخل رمز التحقق المكون من 6 أرقام من تطبيق المصادقة أو اطلب رمزاً عبر البريد/الهاتف.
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

              <form onSubmit={onVerify2Fa} className="flex flex-col gap-4">
                <div>
                  <label htmlFor="twofa-code" className="block text-[13px] font-bold mb-1.5">
                    رمز التحقق (6 أرقام)
                  </label>
                  <input
                    id="twofa-code"
                    type="text"
                    inputMode="numeric"
                    maxLength={6}
                    required
                    value={twoFactorCode}
                    onChange={(e) => setTwoFactorCode(e.target.value.replace(/\D/g, ''))}
                    placeholder="000000"
                    className="num-ltr text-center tracking-[0.4em] text-lg font-extrabold w-full px-3.5 py-3 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] focus:outline-none focus:border-[var(--accent)]"
                  />
                </div>

                <MorphActionButton
                  state={btnState}
                  idleLabel="تأكيد والدخول"
                  loadingLabel="جاري التحقق..."
                  successLabel="تم التأكيد"
                  icon={<ShieldCheck className="w-4 h-4" />}
                />
              </form>

              <div className="mt-4 flex flex-wrap gap-2 justify-center">
                <button
                  type="button"
                  onClick={() => sendChallengeOtp('email')}
                  className="px-3 py-1.5 rounded-full border border-[var(--border-strong)] text-[12px] font-bold inline-flex items-center gap-1.5 cursor-pointer hover:border-[var(--accent)]"
                >
                  <Mail className="w-3.5 h-3.5" />
                  <span>إرسال OTP للبريد</span>
                </button>
                {hasPhone && (
                  <button
                    type="button"
                    onClick={() => sendChallengeOtp('phone')}
                    className="px-3 py-1.5 rounded-full border border-[var(--border-strong)] text-[12px] font-bold inline-flex items-center gap-1.5 cursor-pointer hover:border-[var(--accent)]"
                  >
                    <Phone className="w-3.5 h-3.5" />
                    <span>إرسال OTP للهاتف</span>
                  </button>
                )}
              </div>

              <button
                type="button"
                onClick={() => {
                  setChallengeToken(null);
                  setTwoFactorCode('');
                  setError('');
                  setNotice('');
                }}
                className="mt-4 w-full text-center text-[12.5px] font-bold text-[var(--ink-muted)] hover:text-[var(--ink)] cursor-pointer"
              >
                العودة لتسجيل الدخول
              </button>
            </motion.div>
          )}
        </AnimatePresence>
      </motion.div>
    </div>
  );
}
