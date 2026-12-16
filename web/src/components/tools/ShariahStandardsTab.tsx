'use client';

import React from 'react';
import {
  CRITERION_EXPLAINERS,
  SCHOLARS_DEBT_MAX,
  SHARIAH_STANDARDS,
} from '@/lib/shariah-data';

export function ShariahStandardsTab() {
  return (
    <div className="flex flex-col gap-6">
      <div className="rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6">
        <div className="flex flex-wrap items-center justify-between gap-3 mb-4">
          <div>
            <h2 className="text-lg font-extrabold m-0">حدود المعايير الشرعية الخمسة</h2>
            <p className="text-[13px] text-[var(--ink-muted)] m-0 mt-0.5">
              مقارنة كمية لنسب الفحص المالي المعتمدة لدى أبرز الهيئات والمؤشرات الإسلامية.
            </p>
          </div>
          <span className="px-3 py-1 rounded-full text-[12px] font-bold bg-[var(--accent-soft)] text-[var(--accent)]">
            {SHARIAH_STANDARDS.length} معايير مؤسسية + فتاوى علماء أفراد
          </span>
        </div>

        <div className="overflow-x-auto">
          <table className="w-full border-collapse text-[13.5px]" aria-label="جدول مقارنة المعايير الشرعية">
            <thead>
              <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[12px] text-[var(--ink-muted)]">
                <th scope="col" className="py-3 px-4 text-start">المعيار Standard</th>
                <th scope="col" className="py-3 px-4 text-center">نسبة الإيرادات المحرمة</th>
                <th scope="col" className="py-3 px-4 text-center">نسبة القروض</th>
                <th scope="col" className="py-3 px-4 text-center">نسبة الاستثمارات المحرمة</th>
                <th scope="col" className="py-3 px-4 text-center">نسبة السيولة النقدية</th>
              </tr>
            </thead>
            <tbody>
              {SHARIAH_STANDARDS.map((s) => (
                <tr key={s.id} className="border-b border-[var(--border)]">
                  <td className="py-3.5 px-4">
                    <strong className="block font-extrabold">{s.nameAr}</strong>
                    <span className="text-[11.5px] text-[var(--ink-muted)]">
                      {s.nameEn} · {s.subtitleAr}
                    </span>
                  </td>
                  <td className="py-3.5 px-4 text-center">
                    <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] font-bold text-[12.5px]">
                      ≤ {s.prohibitedRevenueMax}%
                    </span>
                  </td>
                  <td className="py-3.5 px-4 text-center">
                    <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] font-bold text-[12.5px]">
                      ≤ {s.debtMax}%
                    </span>
                  </td>
                  <td className="py-3.5 px-4 text-center">
                    <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] font-bold text-[12.5px]">
                      ≤ {s.prohibitedInvestmentsMax}%
                    </span>
                  </td>
                  <td className="py-3.5 px-4 text-center">
                    <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] font-bold text-[12.5px]">
                      ≤ {s.cashMax}%
                    </span>
                  </td>
                </tr>
              ))}
              <tr className="bg-[var(--bg)]/60">
                <td className="py-3.5 px-4">
                  <strong className="block font-extrabold">فتاوى علماء أفراد</strong>
                  <span className="text-[11.5px] text-[var(--ink-muted)]">
                    Individual scholars · اجتهادات فردية — غير معتمدة لدى معظم المؤسسات
                  </span>
                </td>
                <td className="py-3.5 px-4 text-center text-[var(--ink-muted)]">—</td>
                <td className="py-3.5 px-4 text-center">
                  <span className="num-ltr inline-block px-2.5 py-1 rounded-full bg-[var(--gold)]/15 text-[var(--gold)] font-bold text-[12.5px]">
                    ≤ {SCHOLARS_DEBT_MAX}%
                  </span>
                </td>
                <td className="py-3.5 px-4 text-center text-[var(--ink-muted)]">—</td>
                <td className="py-3.5 px-4 text-center text-[var(--ink-muted)]">—</td>
              </tr>
            </tbody>
          </table>
        </div>

        <p className="text-[12.5px] text-[var(--ink-muted)] mt-4 mb-0">
          فتاوى علماء أفراد تُجيز الاستثمار في الشركات التي تصل مديونيتها إلى {SCHOLARS_DEBT_MAX}%، وهي غير معتمدة لدى معظم المؤسسات المالية الإسلامية.
        </p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {CRITERION_EXPLAINERS.map((item) => (
          <div key={item.en} className="rounded-2xl bg-[var(--surface)] border border-[var(--border)] p-6">
            <span className="px-3 py-1 rounded-full text-[11.5px] font-bold bg-[var(--accent-soft)] text-[var(--accent)]">
              {item.en}
            </span>
            <h2 className="text-lg font-extrabold mt-3 mb-1.5">{item.ar}</h2>
            <p className="text-[14px] text-[var(--ink-secondary)] m-0">{item.formula}</p>
          </div>
        ))}
      </div>
    </div>
  );
}
