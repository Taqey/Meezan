import type { NextStepDto } from '@meezan/core/contracts/assistant/NextStepDto';
import { useCallback } from 'react';
import { useDueText } from '@/lib/dates/useDueText';
import { formatPercent } from '@/lib/format/formatPercent';
import { isolate } from '@/lib/i18n/isolate';
import { isolateName } from '@/lib/i18n/isolateName';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

export interface StepText {
  title: string;
  note: string;
  action: string;
}

/** The server sends a code and its numbers; the words are written here. */
export function useStepText(): (step: NextStepDto, options?: { started?: boolean }) => StepText {
  const { t } = useLocale();
  const money = useMoney();
  const due = useDueText();
  return useCallback((step, options) => {
    const amount = money(step.amount ?? 0);
    const name = isolateName(step.name ?? '');
    const text = (title: string, note: string, action: string): StepText => ({ title, note, action });
    switch (step.code) {
      case 'setup': return text(t('step.setup.title'), t('step.setup.note'), t('step.start'));
      case 'recordIncome': return text(t('step.income.title'), t('step.income.note'), t('step.income.action'));
      case 'closeGap': return text(t('step.closeGap.title', { amount }), t('step.closeGap.note'), t('step.closeGap.action'));
      case 'coverOverspend': return text(t('step.cover.title', { amount }), t('step.cover.note'), t('home.cover'));
      case 'slowExtras': return text(t('home.overExtras', { amount }), `${(step.savingsExpected ?? 0) < (step.savingsTarget ?? 0) ? `${t('home.savingsWillBe', { expected: money(step.savingsExpected ?? 0), target: money(step.savingsTarget ?? 0) })} ` : ''}${t('step.slow.note')}`, t('step.slow.action'));
      case 'dueSoon': return text(t('step.due.title', { name, amount }), t('step.due.note', { when: step.on ? due(step.on) : '' }), t('step.seeCommitments'));
      case 'payHighDebt': return text(step.amount ? t('step.debt.extra', { amount, name }) : t('step.debt.title', { name }), t('step.debt.note', { rate: isolate(formatPercent(step.rate ?? 0, { digits: 1 })) }), t('step.seeCommitments'));
      case 'fillEmergency': return text(t('step.emergency.title', { amount }), t('step.emergency.note'), t('step.emergency.action'));
      case 'saveAnything': return text(t('step.save.title'), t('step.save.note'), t('step.save.action'));
      case 'startInvesting': return text(t('step.invest.title'), t(options?.started ? 'step.invest.resume' : 'step.invest.note'), t(options?.started ? 'common.continue' : 'step.start'));
      // A code from a newer server must never blank the screen.
      default: return text(t('step.onTrack.title'), t('step.onTrack.note'), t('step.onTrack.action'));
    }
  }, [due, money, t]);
}
