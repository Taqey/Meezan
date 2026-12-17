'use client';

import { ExternalLink, FileText } from 'lucide-react';
import type { StartaFundSnapshot } from '@/lib/fund-description';
import type { FundDetail } from '@/hooks/markets/useFundDetailData';
import { FundMetricBox as MetricBox } from './FundMetricBox';

interface FundDetailHeaderProps {
  effectiveFund: FundDetail;
  displayTitle: string;
  managerName?: string | null;
  bankLabel?: string | null;
  effectiveLogo: string | null;
  effectiveProspectusUrl: string | null;
  extraProspectusUrls: Array<{ label: string; url: string }>;
  ytdReturn: number | null;
  startaMatch: StartaFundSnapshot | null;
  effectivePrice: number | null;
  effectiveCurrency: string;
  ret3M: number | null;
  ret6M: number | null;
}

export function FundDetailHeader({
  effectiveFund,
  displayTitle,
  managerName,
  bankLabel,
  effectiveLogo,
  effectiveProspectusUrl,
  extraProspectusUrls,
  ytdReturn,
  startaMatch,
  effectivePrice,
  effectiveCurrency,
  ret3M,
  ret6M,
}: FundDetailHeaderProps) {
  return (
    <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm">
      <div className="flex flex-wrap items-start justify-between gap-4 mb-6">
        <div className="flex items-start gap-4">
          {effectiveLogo ? (
            <img
              src={effectiveLogo}
              alt={displayTitle}
              width={56}
              height={56}
              decoding="async"
              className="w-14 h-14 rounded-2xl object-cover bg-[var(--bg)] border border-[var(--border)] shrink-0"
            />
          ) : (
            <span className="w-14 h-14 rounded-2xl bg-[var(--accent-soft)] text-[var(--accent)] font-extrabold text-xl grid place-items-center shrink-0">
              {displayTitle.slice(0, 1)}
            </span>
          )}
          <div>
            <div className="flex flex-wrap gap-2 mb-2">
              <span className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--surface-subtle)]">
                {effectiveFund.typeNameAr || 'صندوق استثماري'}
              </span>
              <span className={`px-3 py-1 rounded-full text-[12px] font-bold ${effectiveFund.isIslamic ? 'bg-[var(--good-soft)] text-[var(--good)]' : 'bg-[var(--surface-subtle)]'}`}>
                {effectiveFund.isIslamic ? 'متوافق شرعياً' : 'تقليدي'}
              </span>
              {bankLabel && (
                <span className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--accent-soft)] text-[var(--accent)]">
                  {bankLabel}
                </span>
              )}
            </div>
            <h1 className="text-2xl sm:text-3xl font-extrabold m-0">{displayTitle}</h1>
            {managerName && (
              <p className="text-[14px] text-[var(--ink-muted)] mt-1 mb-0">{managerName}</p>
            )}
          </div>
        </div>

        <div className="flex flex-wrap items-center gap-3">
          {effectiveProspectusUrl ? (
            <a
              href={effectiveProspectusUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold no-underline text-[var(--ink)] hover:border-[var(--accent)]"
            >
              <FileText className="w-4 h-4 text-[var(--accent)]" />
              <span>نشرة الاكتتاب</span>
              <ExternalLink className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
            </a>
          ) : (
            <span className="inline-flex items-center gap-1.5 px-3.5 py-2 rounded-full bg-[var(--bg)] border border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
              <FileText className="w-3.5 h-3.5" />
              <span>نشرة الاكتتاب غير مضافة بعد</span>
            </span>
          )}
          {extraProspectusUrls.map((extra) => (
            <a
              key={extra.url}
              href={extra.url}
              target="_blank"
              rel="noopener noreferrer"
              className="inline-flex items-center gap-1.5 px-4 py-2.5 rounded-full border border-[var(--border-strong)] bg-[var(--bg)] text-[13px] font-bold no-underline text-[var(--ink)] hover:border-[var(--accent)]"
            >
              <FileText className="w-4 h-4 text-[var(--accent)]" />
              <span>{extra.label}</span>
              <ExternalLink className="w-3.5 h-3.5 text-[var(--ink-muted)]" />
            </a>
          ))}

          {ytdReturn != null && (
            <div className="text-end p-4 rounded-2xl bg-[var(--good-soft)]">
              <span className="block text-[12px] text-[var(--good)] font-bold">عائد العام الحالي (YTD)</span>
              <strong className="num-ltr text-2xl font-extrabold text-[var(--good)]">
                {ytdReturn >= 0 ? '+' : ''}{ytdReturn.toFixed(2)}%
              </strong>
            </div>
          )}
        </div>
      </div>

      <div className="grid grid-cols-2 sm:grid-cols-4 gap-3">
        <MetricBox
          label={
            startaMatch?.latestNav != null && startaMatch.latestNav > 0 && startaMatch.lastNavDate ? (
              <>
                سعر الوثيقة{' '}
                <span className="whitespace-nowrap num-ltr">({startaMatch.lastNavDate})</span>
              </>
            ) : (
              'سعر الوثيقة'
            )
          }
          val={effectivePrice != null ? `${effectivePrice.toFixed(2)} ${effectiveCurrency}` : '—'}
        />
        <MetricBox label="عائد 3 أشهر" val={ret3M != null ? `${ret3M >= 0 ? '+' : ''}${ret3M.toFixed(2)}%` : '—'} />
        <MetricBox label="عائد 6 أشهر" val={ret6M != null ? `${ret6M >= 0 ? '+' : ''}${ret6M.toFixed(2)}%` : '—'} />
        <MetricBox label="المصاريف الإدارية" val={effectiveFund.managementFee != null ? `${effectiveFund.managementFee}%` : '—'} />
      </div>
    </div>
  );
}
