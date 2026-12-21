'use client';

import React, { useEffect, useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { CheckCircle2, Mail, Phone, Save, User } from 'lucide-react';
import { useAuth } from '@/context/AuthContext';
import { apiFetch, formatApiError, type AuthUser } from '@/lib/api';
import { EmailVerificationBanner } from '@/components/auth/EmailVerificationBanner';
import {
  MEEZAN_SPRING,
  MorphActionButton,
  StaggerGroup,
  StaggerItem,
  type MorphButtonState,
} from '@/components/motion/MeezanMotion';

export function ProfileEditCard() {
  const { user, refreshUser } = useAuth();
  const [fullName, setFullName] = useState(user?.fullName ?? '');
  const [email, setEmail] = useState(user?.email ?? '');
  const [phoneNumber, setPhoneNumber] = useState(user?.phoneNumber ?? '');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [btnState, setBtnState] = useState<MorphButtonState>('idle');

  useEffect(() => {
    if (!user) return;
    setFullName(user.fullName ?? '');
    setEmail(user.email ?? '');
    setPhoneNumber(user.phoneNumber ?? '');
  }, [user]);

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setNotice('');
    setBtnState('loading');
    try {
      await apiFetch<AuthUser>('/api/auth/me', {
        method: 'PUT',
        auth: true,
        body: JSON.stringify({
          fullName: fullName.trim(),
          email: email.trim(),
          phoneNumber: phoneNumber.trim() || null,
        }),
      });
      await refreshUser();
      setNotice('تم تحديث بيانات حسابك بنجاح.');
      setBtnState('success');
      setTimeout(() => setBtnState('idle'), 1600);
    } catch (err) {
      setError(formatApiError(err, 'تعذر حفظ البيانات.'));
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
    }
  };

  return (
    <motion.div
      initial={{ opacity: 0, y: 12 }}
      animate={{ opacity: 1, y: 0 }}
      transition={MEEZAN_SPRING}
      className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-7"
    >
      <div className="mb-5">
        <h2 className="text-lg font-extrabold m-0 mb-1">تعديل البيانات الشخصية</h2>
        <p className="text-[13px] text-[var(--ink-secondary)] m-0">
          عدّل اسمك، بريدك الإلكتروني، أو رقم الهاتف لإشعارات الأمان ورموز التحقق (OTP).
        </p>
      </div>

      <AnimatePresence mode="wait">
        {error && (
          <motion.div
            key="err"
            initial={{ opacity: 0, y: -6 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -4 }}
            className="mb-4 px-4 py-3 rounded-xl bg-[var(--bad-soft)] border border-[var(--bad)]/25 text-[var(--bad)] text-[13px] font-semibold"
          >
            {error}
          </motion.div>
        )}
        {notice && (
          <motion.div
            key="ok"
            initial={{ opacity: 0, y: -6 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -4 }}
            className="mb-4 px-4 py-3 rounded-xl bg-[var(--good-soft)] border border-[var(--good)]/25 text-[var(--good)] text-[13px] font-semibold flex items-center gap-2"
          >
            <CheckCircle2 className="w-4 h-4 shrink-0" />
            <span>{notice}</span>
          </motion.div>
        )}
      </AnimatePresence>

      {user?.emailConfirmed === false && (
        <EmailVerificationBanner email={user.email} onVerified={refreshUser} />
      )}

      <form onSubmit={handleSave}>
        <StaggerGroup className="flex flex-col gap-4">
          <StaggerItem>
            <label htmlFor="profile-name" className="text-[13px] font-bold mb-1.5 flex items-center gap-1.5">
              <User className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
              <span>الاسم الكامل</span>
            </label>
            <input
              id="profile-name"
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
            <div className="flex items-center justify-between gap-2 mb-1.5">
              <label htmlFor="profile-email" className="text-[13px] font-bold flex items-center gap-1.5">
                <Mail className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
                <span>البريد الإلكتروني</span>
              </label>
              {user?.emailConfirmed !== false ? (
                <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-[var(--good-soft)] text-[var(--good)] text-[11px] font-bold">
                  <CheckCircle2 className="w-3 h-3" />
                  <span>موثّق</span>
                </span>
              ) : (
                <span className="inline-flex items-center gap-1 px-2 py-0.5 rounded-full bg-[var(--warn-soft)] text-[var(--warn)] text-[11px] font-bold">
                  غير موثّق
                </span>
              )}
            </div>
            <input
              id="profile-email"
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
            <label htmlFor="profile-phone" className="text-[13px] font-bold mb-1.5 flex items-center gap-1.5">
              <Phone className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
              <span>رقم الهاتف (اختياري)</span>
            </label>
            <input
              id="profile-phone"
              type="tel"
              autoComplete="tel"
              value={phoneNumber}
              onChange={(e) => setPhoneNumber(e.target.value)}
              placeholder="+2010XXXXXXXX"
              className="num-ltr w-full px-3.5 py-2.5 rounded-xl border border-[var(--border-strong)] bg-[var(--bg)] text-[var(--ink)] text-[14px] focus:outline-none focus:border-[var(--accent)] transition-colors"
            />
          </StaggerItem>

          <StaggerItem className="pt-1">
            <MorphActionButton
              state={btnState}
              idleLabel="حفظ التغييرات"
              loadingLabel="جاري الحفظ..."
              successLabel="تم حفظ بياناتك"
              icon={<Save className="w-4 h-4" />}
            />
          </StaggerItem>
        </StaggerGroup>
      </form>
    </motion.div>
  );
}
