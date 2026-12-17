'use client';

import { X } from 'lucide-react';
import type { FundRow } from '@/components/markets/types';
import { matchStartaFund, type StartaFundSnapshot } from '@/lib/fund-description';
import { resolveFundShortName, resolveFundYtdReturn } from '@/lib/fund-display';

interface FundComparatorBarProps {
  compareIds: FundRow[];
  startaFunds: StartaFundSnapshot[];
  onClear: () => void;
}

export function FundComparatorBar({ compareIds, startaFunds, onClear }: FundComparatorBarProps) {
  if (compareIds.length === 0) return null;

  return (
    <div className="mb-5 rounded-2xl bg-[var(--surface)] border border-[var(--accent)] p-5 shadow-sm">
      <div className="flex items-center justify-between mb-3">
        <strong className="text-[14.5px] text-[var(--accent)]">
          مقارنة الصناديق ({compareIds.length} / 3)
        </strong>
        <button
          type="button"
          onClick={onClear}
          className="text-[12.5px] font-bold text-[var(--bad)] inline-flex items-center gap-1 cursor-pointer"
        >
          <X className="w-3.5 h-3.5" />
          <span>مسح المقارنة</span>
        </button>
      </div>
      <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
        {compareIds.map((cf) => {
          const matched = matchStartaFund(cf, startaFunds);
          const effRet = resolveFundYtdReturn(cf, matched);
          const shortName = resolveFundShortName(cf);
          return (
            <div key={cf.id} className="p-4 rounded-xl bg-[var(--bg)] border border-[var(--border)]">
              <strong className="block text-[14px] mb-2">{shortName}</strong>
              <div className="text-[12.5px] flex justify-between py-1 border-b border-[var(--border)]">
                <span className="text-[var(--ink-muted)]">عائد العام الحالي</span>
                <strong className={`num-ltr ${effRet != null && effRet < 0 ? 'text-[var(--bad)]' : 'text-[var(--good)]'}`}>
                  {effRet != null ? `${effRet.toFixed(2)}%` : '—'}
                </strong>
              </div>
              <div className="text-[12.5px] flex justify-between py-1 border-b border-[var(--border)]">
                <span className="text-[var(--ink-muted)]">المصاريف الإدارية</span>
                <strong className="num-ltr">{cf.managementFee != null ? `${cf.managementFee}%` : '—'}</strong>
              </div>
              <div className="text-[12.5px] flex justify-between py-1">
                <span className="text-[var(--ink-muted)]">الشرعية</span>
                <strong>{cf.isIslamic ? 'متوافق شرعياً' : 'تقليدي'}</strong>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}
