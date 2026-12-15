import React from 'react';
import Link from 'next/link';
import { BrandMark } from '@/components/BrandMark';

export function DesktopFooter() {
  return (
    <footer className="no-print hidden lg:block border-t border-[var(--border)] bg-[var(--surface)] py-12 mt-16">
      <div className="max-w-[1240px] mx-auto px-6 grid grid-cols-3 gap-8 pb-8 border-b border-[var(--border)]">
        <div>
          <BrandMark />
          <p className="mt-3 text-[13.5px] text-[var(--ink-secondary)] max-w-sm leading-relaxed">
            مساعدك الاقتصادي الشخصي للسوق المصري: تخطيط الميزانية والطوارئ، قرارات الكاش والتقسيط والعقار، وأفضل الصناديق الشرعية.
          </p>
        </div>
        <div className="flex flex-col gap-2 text-[13.5px]">
          <strong className="text-[var(--ink)] mb-1">المساعد والأكاديمية</strong>
          <Link href="/assistant" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">المساعد الاقتصادي الشامل</Link>
          <Link href="/learn" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">أكاديمية ميزان (6 مسارات)</Link>
          <Link href="/tools" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">حاسبة التطهير والمعايير الشرعية</Link>
        </div>
        <div className="flex flex-col gap-2 text-[13.5px]">
          <strong className="text-[var(--ink)] mb-1">الأسواق المصرية</strong>
          <Link href="/markets?tab=funds" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">الصناديق الاستثمارية</Link>
          <Link href="/markets?tab=stocks" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">الأسهم والقيمة العادلة</Link>
          <Link href="/markets?tab=indices" className="text-[var(--ink-secondary)] no-underline hover:text-[var(--accent)]">المؤشرات الرسمية</Link>
        </div>
      </div>
      <div className="max-w-[1240px] mx-auto px-6 pt-6 flex flex-wrap justify-between gap-2 text-[12px] text-[var(--ink-muted)]">
        <span>© 2026 ميزان — المساعد الاقتصادي المصري</span>
        <span>البيانات والأرقام تعليمية استرشادية وليست توصية استثمارية أو فتوى ملزمة</span>
      </div>
    </footer>
  );
}
