import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import { cairoToday } from '@/lib/dates/cairoToday';
import { useDates } from '@/lib/dates/useDates';
import { useErrorText } from '@/lib/errors/useErrorText';
import { sharePdf } from '@/lib/files/sharePdf';
import { formatPercent } from '@/lib/format/formatPercent';
import { useBusy } from '@/lib/motion/useBusy';
import { useMoney } from '@/lib/preferences/useMoney';
import { palette } from '@/lib/theme/palette';
import { toast } from '@/lib/toast/toast';
import { useLocale } from '@/providers/useLocale';
import { planHtml } from './planHtml';
import { bucketColor } from './planRows';
import type { PlanRow } from './planRows';
import { useEmergency } from '@/lib/queries/useEmergency';
import { usePlanLines } from './usePlanLines';

/** The plan as a PDF, drawn on the phone. Hidden amounts stay hidden, and own stocks are a percentage without names. */
export function usePlanPdf() {
  const { t, lang, count } = useLocale();
  const money = useMoney();
  const dates = useDates();
  const errorText = useErrorText();
  const lines = usePlanLines();
  const emergency = useEmergency().data;
  const { phase, run } = useBusy();
  const save = (plan: InvestmentPlanDto, rows: readonly PlanRow[]) => {
    const amount = plan.monthly + plan.lumpSum;
    const top = new Map(plan.allocations.map((a) => [a.bucket as string, a.top]));
    const html = planHtml({
      lang, title: t('pdf.title'), date: t('pdf.date', { date: dates.full(cairoToday()) }), nature: t(`band.${plan.band}`), natureNote: t(`band.${plan.band}.note`),
      amounts: [[t('plan.monthly'), money(plan.monthly)], ...(plan.lumpSum ? [[t('plan.lump'), money(plan.lumpSum)] as const] : [])],
      heads: [t('pdf.kind'), t('pdf.percent'), t('pdf.amount'), t('pdf.fund'), t('pdf.return')],
      rows: rows.map((r) => {
        const fund = r.bucket === 'stocks' ? undefined : top.get(r.bucket);
        return { color: palette.light[bucketColor[r.bucket]], percent: r.percent, cells: [t(`bucket.${r.bucket}`), formatPercent(r.percent), money((amount * r.percent) / 100), fund?.name ?? '—', fund?.returnYtd === undefined ? '—' : formatPercent(fund.returnYtd, { sign: true })] };
      }),
      sections: [
        ...(emergency ? [{ title: t('pdf.emergency'), lines: [t('pdf.emergencyText', { saved: money(emergency.saved), target: money(emergency.target), months: count('month', emergency.months) })] }] : []),
        { title: t('common.howComputed'), lines: lines(plan) },
      ],
      legal: t('pdf.legal'),
    });
    void run(() => sharePdf(html, t('pdf.title')), (shared) => { if (!shared) toast(t('download.failed')); }, (error) => toast(errorText(error)));
  };
  return { phase, save };
}
