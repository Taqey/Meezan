'use client';

import React, { useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { AlertCircle, CheckCircle2, MailCheck, Send } from 'lucide-react';
import { apiFetch, formatApiError, type AuthUser } from '@/lib/api';
import { OtpCodeInput } from '@/components/auth/OtpCodeInput';
import {
  MEEZAN_SPRING,
  MorphActionButton,
  type MorphButtonState,
} from '@/components/motion/MeezanMotion';

export function EmailVerificationBanner({
  email,
  onVerified,
}: {
  email: string;
  onVerified: () => Promise<AuthUser | null> | void;
}) {
  const [step, setStep] = useState<'idle' | 'code'>('idle');
  const [code, setCode] = useState('');
  const [sending, setSending] = useState(false);
  const [btnState, setBtnState] = useState<MorphButtonState>('idle');
  const [notice, setNotice] = useState('');
  const [error, setError] = useState('');

  const handleSend = async () => {
    setError('');
    setNotice('');
    setSending(true);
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
          : res?.message || 'تم إرسال رمز التحقق إلى بريدك الإلكتروني.'
      );
      setStep('code');
    } catch (err) {
      setError(formatApiError(err, 'تعذر إرسال رمز التحقق.'));
    } finally {
      setSending(false);
    }
  };

  const handleVerify = async (submittedCode?: string) => {
    const finalCode = (submittedCode ?? code).trim();
    if (finalCode.length < 6) return;
    setError('');
    setBtnState('loading');
    try {
      await apiFetch<AuthUser>('/api/auth/email/verify', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({ code: finalCode }),
      });
      setBtnState('success');
      setNotice('تم توثيق بريدك الإلكتروني بنجاح.');
      await onVerified();
    } catch (err) {
      setError(formatApiError(err, 'رمز التحقق غير صحيح.'));
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  return (
    <motion.div
      initial={{ opacity: 0, y: -6 }}
      animate={{ opacity: 1, y: 0 }}
      transition={MEEZAN_SPRING}
      className="mb-5 rounded-2xl bg-[var(--warn-soft)]/70 border border-[var(--warn)]/35 p-4 space-y-3"
    >
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div className="flex items-start gap-2.5 min-w-0">
          <AlertCircle className="w-4 h-4 text-[var(--warn)] shrink-0 mt-0.5" />
          <div className="text-[12.5px] leading-relaxed">
            <strong className="block text-[var(--ink)]">بريدك الإلكتروني غير موثّق بعد</strong>
            <span className="text-[var(--ink-secondary)]">
              أكّد ملكيتك للعنوان <span className="num-ltr font-bold">{email}</span> برمز مكوّن من 6 أرقام.
            </span>
          </div>
        </div>
        <button
          type="button"
          disabled={sending}
          onClick={() => void handleSend()}
          className="px-3.5 py-1.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[12px] font-bold inline-flex items-center gap-1.5 cursor-pointer hover:brightness-105 disabled:opacity-60"
        >
          <Send className="w-3.5 h-3.5" />
          <span>{sending ? 'جاري الإرسال...' : step === 'code' ? 'إعادة الإرسال' : 'إرسال الرمز'}</span>
        </button>
      </div>

      <AnimatePresence mode="wait">
        {error && (
          <motion.p
            key="err"
            initial={{ opacity: 0, y: -4 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0 }}
            className="text-[12.5px] font-semibold text-[var(--bad)] m-0"
          >
            {error}
          </motion.p>
        )}
        {notice && (
          <motion.p
            key="ok"
            initial={{ opacity: 0, y: -4 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0 }}
            className="text-[12.5px] font-semibold text-[var(--good)] m-0 flex items-center gap-1.5"
          >
            <CheckCircle2 className="w-3.5 h-3.5 shrink-0" />
            <span>{notice}</span>
          </motion.p>
        )}
      </AnimatePresence>

      <AnimatePresence>
        {step === 'code' && (
          <motion.div
            initial={{ opacity: 0, height: 0 }}
            animate={{ opacity: 1, height: 'auto' }}
            exit={{ opacity: 0, height: 0 }}
            className="space-y-3 pt-1 overflow-hidden"
          >
            <OtpCodeInput
              value={code}
              onChange={setCode}
              error={btnState === 'error'}
              verified={btnState === 'success'}
              autoFocus
              onComplete={(c) => void handleVerify(c)}
            />
            <MorphActionButton
              type="button"
              state={btnState}
              onClick={() => void handleVerify()}
              disabled={code.length < 6}
              idleLabel="تأكيد البريد الإلكتروني"
              loadingLabel="جاري التحقق..."
              successLabel="تم التوثيق"
              icon={<MailCheck className="w-4 h-4" />}
              className="py-2.5 text-[13.5px]"
            />
          </motion.div>
        )}
      </AnimatePresence>
    </motion.div>
  );
}
