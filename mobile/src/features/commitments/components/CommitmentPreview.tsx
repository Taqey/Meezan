import type { CommitmentBody } from '@meezan/core/contracts/money/CommitmentBody';
import { commitmentReserve } from '@meezan/core/money/commitmentReserve';
import { addMonths } from '@meezan/core/money/dates/addMonths';
import { earlyPaymentSaving } from '@meezan/core/money/earlyPaymentSaving';
import { effectiveYearlyRate } from '@meezan/core/money/effectiveYearlyRate';
import { gameyaStatus } from '@meezan/core/money/gameyaStatus';
import type { ReactNode } from 'react';
import { View } from 'react-native';
import { Panel } from '@/components/ui/Panel';
import { PanelFact } from '@/components/ui/PanelFact';
import { RollingNumber } from '@/components/ui/RollingNumber';
import { Txt } from '@/components/ui/Txt';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useDates } from '@/lib/dates/useDates';
import { formatPercent } from '@/lib/format/formatPercent';
import { useMoney } from '@/lib/preferences/useMoney';
import { useLocale } from '@/providers/useLocale';

/** What this commitment takes every month, worked out while it is being filled in. */
export function CommitmentPreview({ body }: { body: CommitmentBody }) {
  const { t, count } = useLocale();
  const dates = useDates();
  const money = useMoney();
  const today = cairoToday();
  const frame = (title: string, value: number, note: string, facts: ReactNode = null) => (
    <Panel>
      <Txt weight="semibold" color="onPanel">{title}</Txt>
      <RollingNumber personal value={value} size={64} color="figureUp" />
      <Txt color="panelMuted">{note}</Txt>
      {facts ? <View style={{ marginTop: 10 }}>{facts}</View> : null}
    </Panel>
  );
  if (!body.amount) return frame(t('commitments.reserveMonthly'), 0, t('commitments.typeFirst'));
  if (body.gameya) {
    if (!body.gameya.payout) return frame(t('commitments.reserveMonthly'), body.amount, t('commitments.typePayout'));
    const g = gameyaStatus({ today, amount: body.amount, gameya: body.gameya, paidThisMonth: !!body.paidThisMonth });
    return frame(t('commitments.leftToPay'), g.left * body.amount, t('commitments.gameyaLeft', { payments: count('payment', g.left), date: dates.monthYear(g.endMonth) }), <>
      <PanelFact title={t('commitments.gameyaPaid')} value={money(g.paid * body.amount)} />
      <PanelFact title={t('commitments.reserveMonthly')} value={money(body.amount)} />
      <PanelFact title={t('commitments.gameyaGet')} value={dates.monthYear(body.gameya.payoutMonth)} />
      {g.owedAfterPayout ? <PanelFact title={t('commitments.gameyaAfter')} value={money(g.owedAfterPayout)} /> : null}
    </>);
  }
  const { amount, everyMonths, paymentsLeft, nextDue } = body;
  const reserve = commitmentReserve({ ...body, reservedSoFar: body.alreadyReserved, today });
  const rate = body.type === 'creditCard' ? (body.yearlyRate ?? 0) : effectiveYearlyRate(body);
  const saving = paymentsLeft && rate ? earlyPaymentSaving({ amount, everyMonths, paymentsLeft, yearlyRate: rate }) : 0;
  const date = body.dueDayKnown ? dates.full(nextDue) : dates.monthYear(nextDue);
  const facts = [
    paymentsLeft && paymentsLeft > 1 ? <PanelFact key="last" title={t('commitments.lastPayment')} value={dates.monthYear(addMonths(nextDue, (paymentsLeft - 1) * everyMonths))} /> : null,
    paymentsLeft ? <PanelFact key="left" title={t('commitments.leftToPay')} value={money(amount * paymentsLeft)} /> : null,
    rate ? <PanelFact key="rate" title={t('commitments.realRate')} value={formatPercent(rate, { digits: 1 })} /> : null,
    saving > 1 ? <PanelFact key="saving" title={t('commitments.earlySaving')} value={money(saving)} /> : null,
  ].filter(Boolean);
  return frame(t('commitments.reserveMonthly'), reserve || (everyMonths === 1 ? amount : 0), everyMonths === 1 ? t('commitments.beforeSpending') : t('commitments.toFind', { amount: money(amount), date }), facts.length ? facts : null);
}
