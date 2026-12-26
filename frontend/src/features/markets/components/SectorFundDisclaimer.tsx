'use client';

import React from 'react';
import Link from 'next/link';
import { AlertTriangle } from 'lucide-react';

export interface SectorFundDisclaimerProps {
  compact?: boolean;
}

export function SectorFundDisclaimer({ compact = false }: SectorFundDisclaimerProps) {
  return (
    <aside
      role="note"
      aria-label="تنبيه شرعي هام حول الصناديق القطاعية"
      className={`rounded-[24px] border-2 border-[#D97706]/50 bg-[#FEF7EC] text-[#06150F] ${
        compact ? 'p-4' : 'p-5 sm:p-6'
      }`}
    >
      <div className="flex items-start gap-3">
        <AlertTriangle
          size={22}
          aria-hidden="true"
          className="mt-0.5 shrink-0 text-[#B45309]"
        />
        <div className="space-y-1.5">
          <p className="font-heading text-[16px] font-semibold text-[#92400E]">
            تنبيه شرعي هام — الصناديق القطاعية
          </p>
          <p className="text-[15px] leading-relaxed text-[#06150F]/85">
            جميع الصناديق القطاعية المتاحة حالياً في السوق المصري (11 صندوقاً) ليس لها حكم
            شرعي رسمي أو هيئة رقابة شرعية معتمدة حتى الآن، وقد تضم مكونات تقليدية أو شركات
            غير مفحوصة شرعياً. إذا كنت تشترط التوافق الشرعي الكامل، راجع الصناديق الإسلامية
            أو{' '}
            <Link
              href="/markets?tab=stocks&shariah=1"
              className="font-semibold text-[#0A6B4C] underline underline-offset-4"
            >
              فلتر الأسهم المتوافقة شرعياً
            </Link>
            .
          </p>
        </div>
      </div>
    </aside>
  );
}
