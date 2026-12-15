'use client';

import React, { useEffect, useState } from 'react';
import { motion } from 'framer-motion';
import { CheckCircle2, Copy, KeyRound, Shield, ShieldCheck, ShieldOff } from 'lucide-react';
import { apiFetch } from '@/lib/api';
import { useAuth } from '@/context/AuthContext';
import { MorphActionButton, type MorphButtonState } from '@/components/motion/MeezanMotion';

export function TwoFactorSettingsCard() {
  const { user, refreshUser } = useAuth();
  const [enabled, setEnabled] = useState(Boolean(user?.twoFactorEnabled));
  const [sharedKey, setSharedKey] = useState('');
  const [authUri, setAuthUri] = useState('');
  const [code, setCode] = useState('');
  const [disablePassword, setDisablePassword] = useState('');
  const [copied, setCopied] = useState(false);
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [btnState, setBtnState] = useState<MorphButtonState>('idle');

  useEffect(() => {
    let active = true;
    apiFetch<{ twoFactorEnabled: boolean }>('/api/auth/2fa/status', { auth: true })
      .then((res) => {
        if (active) setEnabled(res.twoFactorEnabled);
      })
      .catch(() => {
        // fallback to user state
      });
    return () => {
      active = false;
    };
  }, []);

  const handleStartSetup = async () => {
    setError('');
    setNotice('');
    try {
      const setup = await apiFetch<{
        sharedKey: string;
        authenticatorUri: string;
        twoFactorEnabled: boolean;
      }>('/api/auth/2fa/setup', { method: 'POST', auth: true });
      setSharedKey(setup.sharedKey);
      setAuthUri(setup.authenticatorUri);
      setEnabled(setup.twoFactorEnabled);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر بدء إعداد المصادقة الثنائية.');
    }
  };

  const handleEnable = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setNotice('');
    setBtnState('loading');
    try {
      const res = await apiFetch<{ twoFactorEnabled: boolean; message: string }>('/api/auth/2fa/enable', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({ code }),
      });
      setEnabled(res.twoFactorEnabled);
      setNotice(res.message);
      setSharedKey('');
      setAuthUri('');
      setCode('');
      setBtnState('success');
      await refreshUser();
      setTimeout(() => setBtnState('idle'), 1000);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر تفعيل المصادقة الثنائية.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  const handleDisable = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setNotice('');
    setBtnState('loading');
    try {
      const res = await apiFetch<{ twoFactorEnabled: boolean; message: string }>('/api/auth/2fa/disable', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({ password: disablePassword }),
      });
      setEnabled(res.twoFactorEnabled);
      setDisablePassword('');
      setNotice(res.message);
      setBtnState('success');
      await refreshUser();
      setTimeout(() => setBtnState('idle'), 1000);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'تعذر إيقاف المصادقة الثنائية.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  const copyKey = async () => {
    if (!sharedKey) return;
    await navigator.clipboard.writeText(sharedKey.replace(/\s+/g, ''));
    setCopied(true);
    setTimeout(() => setCopied(false), 1800);
  };

  return (
    <motion.div
      initial={{ opacity: 0, y: 12 }}
      animate={{ opacity: 1, y: 0 }}
      className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-7 shadow-sm"
    >
      <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
        <div className="flex items-center gap-3">
          <div
            className={`w-11 h-11 rounded-2xl flex items-center justify-center ${
              enabled ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]'
            }`}
          >
            {enabled ? <ShieldCheck className="w-6 h-6" /> : <Shield className="w-6 h-6" />}
          </div>
          <div>
            <h2 className="text-lg font-extrabold m-0">المصادقة الثنائية (2FA)</h2>
            <p className="text-[13px] text-[var(--ink-secondary)] m-0">
              اختر تفعيل أو إيقاف التحقق الثنائي عبر تطبيق المصادقة أو OTP.
            </p>
          </div>
        </div>

        <span
          className={`px-3 py-1 rounded-full text-[12px] font-bold ${
            enabled
              ? 'bg-[var(--good-soft)] text-[var(--good)]'
              : 'bg-[var(--surface-subtle)] text-[var(--ink-muted)]'
          }`}
        >
          {enabled ? 'مفعّلة' : 'غير مفعّلة'}
        </span>
      </div>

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

      {!enabled && !sharedKey && (
        <div className="pt-2">
          <p className="text-[13.5px] text-[var(--ink-secondary)] leading-relaxed mb-4">
            عند تفعيل المصادقة الثنائية، سيُطلب منك رمز تحقق مكون من 6 أرقام عند تسجيل الدخول لحماية حسابك ومحفظتك.
          </p>
          <button
            type="button"
            onClick={handleStartSetup}
            className="px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] font-bold text-[13.5px] inline-flex items-center gap-2 cursor-pointer hover:brightness-105"
          >
            <KeyRound className="w-4 h-4" />
            <span>إعداد وتفعيل المصادقة الثنائية</span>
          </button>
        </div>
      )}

      {!enabled && sharedKey && (
        <form onSubmit={handleEnable} className="mt-4 space-y-4 border-t border-[var(--border)] pt-5">
          <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
            <p className="text-[13px] font-bold mb-2">
              1. أضف المفتاح التالي في تطبيق المصادقة (Google Authenticator / Authy):
            </p>
            <div className="flex flex-wrap items-center justify-between gap-2 p-3 rounded-xl bg-[var(--surface)] border border-[var(--border-strong)]">
              <code className="num-ltr text-[13px] font-bold tracking-wider select-all">{sharedKey}</code>
              <button
                type="button"
                onClick={copyKey}
                className="px-3 py-1.5 rounded-lg bg-[var(--surface-subtle)] text-[12px] font-bold inline-flex items-center gap-1.5 cursor-pointer"
              >
                {copied ? <CheckCircle2 className="w-3.5 h-3.5 text-[var(--good)]" /> : <Copy className="w-3.5 h-3.5" />}
                <span>{copied ? 'تم النسخ' : 'نسخ المفتاح'}</span>
              </button>
            </div>
            {authUri && (
              <a
                href={authUri}
                className="mt-2 inline-block text-[12px] font-bold text-[var(--accent)] hover:underline"
              >
                فتح مباشرة في تطبيق المصادقة على جهازك
              </a>
            )}
          </div>

          <div>
            <label htmlFor="enable-2fa-code" className="block text-[13px] font-bold mb-1.5">
              2. أدخل الرمز المكون من 6 أرقام لتأكيد التفعيل
            </label>
            <input
              id="enable-2fa-code"
              type="text"
              inputMode="numeric"
              maxLength={6}
              required
              value={code}
              onChange={(e) => setCode(e.target.value.replace(/\D/g, ''))}
              placeholder="000000"
              className="num-ltr text-center tracking-[0.4em] text-lg font-extrabold w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)]"
            />
          </div>

          <MorphActionButton
            state={btnState}
            idleLabel="تفعيل المصادقة الثنائية"
            loadingLabel="جاري التفعيل..."
            successLabel="تم التفعيل"
            icon={<ShieldCheck className="w-4 h-4" />}
          />
        </form>
      )}

      {enabled && (
        <form onSubmit={handleDisable} className="mt-4 space-y-4 border-t border-[var(--border)] pt-5">
          <p className="text-[13px] text-[var(--ink-secondary)] m-0">
            لإيقاف المصادقة الثنائية، أدخل كلمة مرور حسابك للتأكيد:
          </p>
          <input
            type="password"
            required
            value={disablePassword}
            onChange={(e) => setDisablePassword(e.target.value)}
            placeholder="كلمة المرور الحالية"
            className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[14px]"
          />
          <button
            type="submit"
            disabled={btnState === 'loading'}
            className="px-5 py-2.5 rounded-full bg-[var(--bad-soft)] text-[var(--bad)] border border-[var(--bad)]/30 font-bold text-[13.5px] inline-flex items-center gap-2 cursor-pointer disabled:opacity-50"
          >
            <ShieldOff className="w-4 h-4" />
            <span>{btnState === 'loading' ? 'جاري الإيقاف...' : 'إيقاف المصادقة الثنائية'}</span>
          </button>
        </form>
      )}
    </motion.div>
  );
}
