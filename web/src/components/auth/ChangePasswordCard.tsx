'use client';

import React, { useState } from 'react';
import { AnimatePresence, motion } from 'framer-motion';
import { CheckCircle2, Info, KeyRound } from 'lucide-react';
import { apiFetch, formatApiError } from '@/lib/api';
import { PasswordStrengthInput } from '@/components/auth/PasswordStrengthInput';
import {
  MEEZAN_SPRING,
  MorphActionButton,
  SNAPPY_SPRING,
  StaggerGroup,
  StaggerItem,
  type MorphButtonState,
} from '@/components/motion/MeezanMotion';

export function ChangePasswordCard() {
  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState('');
  const [btnState, setBtnState] = useState<MorphButtonState>('idle');

  const passwordsEntered = confirmPassword.length > 0;
  const passwordsMatch = passwordsEntered && newPassword === confirmPassword;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setNotice('');

    if (newPassword !== confirmPassword) {
      setError('كلمتا المرور غير متطابقتين.');
      setBtnState('error');
      setTimeout(() => setBtnState('idle'), 900);
      return;
    }

    setBtnState('loading');
    try {
      await apiFetch('/api/auth/change-password', {
        method: 'POST',
        auth: true,
        body: JSON.stringify({
          currentPassword: currentPassword || null,
          newPassword,
        }),
      });
      setNotice('تم تحديث كلمة المرور بنجاح.');
      setBtnState('success');
      setTimeout(() => {
        setCurrentPassword('');
        setNewPassword('');
        setConfirmPassword('');
        setBtnState('idle');
      }, 1700);
    } catch (err) {
      setError(formatApiError(err, 'تعذر تغيير كلمة المرور.'));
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
      <div className="mb-4">
        <h2 className="text-lg font-extrabold m-0 mb-1">تغيير كلمة المرور</h2>
        <p className="text-[13px] text-[var(--ink-secondary)] m-0">
          اختر كلمة مرور قوية تحتوي على حروف إنجليزية وأرقام لحماية حسابك.
        </p>
      </div>

      <div className="mb-5 px-3.5 py-2.5 rounded-2xl bg-[var(--accent-soft)] border border-[var(--accent)]/20 text-[12.5px] text-[var(--ink-secondary)] flex items-start gap-2">
        <Info className="w-4 h-4 text-[var(--accent)] shrink-0 mt-0.5" />
        <span>
          لو أنشأت حسابك عبر Google أو Facebook أو X بدون كلمة مرور، اترك خانة «كلمة المرور الحالية» فارغة لتعيين كلمة مرور جديدة.
        </span>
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

      <form onSubmit={handleSubmit}>
        <StaggerGroup className="flex flex-col gap-4">
          <StaggerItem>
            <PasswordStrengthInput
              id="current-pw"
              label="كلمة المرور الحالية (اتركها فارغة لحسابات OAuth)"
              value={currentPassword}
              onChange={setCurrentPassword}
              showStrength={false}
              required={false}
              minLength={0}
              autoComplete="current-password"
            />
          </StaggerItem>

          <StaggerItem>
            <PasswordStrengthInput
              id="new-pw"
              label="كلمة المرور الجديدة"
              value={newPassword}
              onChange={setNewPassword}
              showStrength
              verified={btnState === 'success'}
              verifiedLabel="تم تحديث كلمة المرور"
              autoComplete="new-password"
            />
          </StaggerItem>

          <StaggerItem>
            <PasswordStrengthInput
              id="confirm-pw"
              label="تأكيد كلمة المرور الجديدة"
              value={confirmPassword}
              onChange={setConfirmPassword}
              showStrength={false}
              autoComplete="new-password"
            />
            <AnimatePresence>
              {passwordsEntered && (
                <motion.p
                  key={passwordsMatch ? 'match' : 'mismatch'}
                  initial={{ opacity: 0, y: -3 }}
                  animate={{ opacity: 1, y: 0 }}
                  exit={{ opacity: 0 }}
                  transition={SNAPPY_SPRING}
                  className={`mt-1.5 text-[12px] font-bold m-0 ${
                    passwordsMatch ? 'text-[var(--good)]' : 'text-[var(--bad)]'
                  }`}
                >
                  {passwordsMatch ? '✓ كلمتا المرور متطابقتان' : 'كلمتا المرور غير متطابقتين'}
                </motion.p>
              )}
            </AnimatePresence>
          </StaggerItem>

          <StaggerItem className="pt-1">
            <MorphActionButton
              state={btnState}
              idleLabel="تحديث كلمة المرور"
              loadingLabel="جاري التحديث..."
              successLabel="تم تغيير كلمة المرور"
              icon={<KeyRound className="w-4 h-4" />}
            />
          </StaggerItem>
        </StaggerGroup>
      </form>
    </motion.div>
  );
}
