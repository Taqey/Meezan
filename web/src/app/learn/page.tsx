'use client';

import React, { useEffect, useState } from 'react';
import Link from 'next/link';
import { BookOpen, CheckCircle2, ChevronLeft } from 'lucide-react';
import { BUILTIN_LESSONS, type LearnLessonItem } from '@/data/learn-curriculum';
import {
  CandlestickAtlas,
  IndicatorsGallery,
  PriceChannelDiagram,
  SupportResistanceDiagram,
} from '@/components/learn/TechnicalVisuals';
import { apiFetch } from '@/lib/api';
import { useAuth } from '@/context/AuthContext';
import { SCHOLARS_DEBT_MAX, SHARIAH_STANDARDS } from '@/lib/shariah-data';

const LEARN_KEY = 'meezan_completed_lessons';

export default function LearnPage() {
  const { user } = useAuth();
  const [lessons, setLessons] = useState<LearnLessonItem[]>(BUILTIN_LESSONS);
  const [activeSlug, setActiveSlug] = useState<string>(BUILTIN_LESSONS[0].slug);
  const [completed, setCompleted] = useState<string[]>([]);
  const [quizChoice, setQuizChoice] = useState<number | null>(null);

  useEffect(() => {
    try {
      const raw = localStorage.getItem(LEARN_KEY);
      if (raw) setCompleted(JSON.parse(raw));
    } catch {
      // ignore
    }
    (async () => {
      try {
        const apiLessons = await apiFetch<
          Array<{
            slug: string;
            trackKey: string;
            trackTitleAr: string;
            trackOrder: number;
            lessonOrder: number;
            titleAr: string;
            summaryAr: string;
            contentMarkdown: string;
            actionRoute?: string;
            actionLabelAr?: string;
          }>
        >('/api/public/learn');
        if (Array.isArray(apiLessons) && apiLessons.length > 0) {
          const custom: LearnLessonItem[] = apiLessons
            .filter((x) => !BUILTIN_LESSONS.some((b) => b.slug === x.slug))
            .map((x) => ({
              slug: x.slug,
              trackKey: x.trackKey,
              trackTitleAr: x.trackTitleAr,
              trackOrder: x.trackOrder,
              lessonOrder: x.lessonOrder,
              titleAr: x.titleAr,
              summaryAr: x.summaryAr,
              bullets: x.contentMarkdown.split('\n').filter(Boolean),
              quiz: { question: 'هل راجعت نقاط الدرس الأساسية؟', options: ['نعم، واضحة ومفهومة'], correctIndex: 0 },
              actionRoute: x.actionRoute,
              actionLabelAr: x.actionLabelAr,
            }));
          if (custom.length) setLessons([...BUILTIN_LESSONS, ...custom]);
        }
      } catch {
        // built-in curriculum always available
      }
    })();
  }, []);

  const current = lessons.find((l) => l.slug === activeSlug) ?? lessons[0];
  const progressPct = Math.round((completed.length / lessons.length) * 100);

  const markComplete = async (slug: string) => {
    const next = completed.includes(slug) ? completed : [...completed, slug];
    setCompleted(next);
    localStorage.setItem(LEARN_KEY, JSON.stringify(next));
    if (user) {
      try {
        await apiFetch('/api/me/profile', {
          method: 'PUT',
          auth: true,
          body: JSON.stringify({ completedLessonsJson: JSON.stringify(next) }),
        });
      } catch {
        // ignore
      }
    }
  };

  const selectLesson = (slug: string) => {
    setActiveSlug(slug);
    setQuizChoice(null);
  };

  return (
    <div className="max-w-[1240px] mx-auto px-4 sm:px-6 py-9">
      <header className="flex flex-wrap items-end justify-between gap-4 mb-7">
        <div>
          <h1 className="text-[clamp(26px,3.2vw,36px)] font-extrabold m-0 mb-2">أكاديمية ميزان التعليمية</h1>
          <p className="text-[15px] text-[var(--ink-secondary)] m-0">
            تدرّج من أساسيات الفلوس في مصر وحتى التحليل الأساسي والشموع اليابانية والمؤشرات وكواليس السوق.
          </p>
        </div>

        <div className="min-w-[230px] p-3.5 rounded-2xl bg-[var(--surface)] border border-[var(--border)]">
          <div className="flex justify-between text-[12.5px] font-bold mb-1.5">
            <span>تقدمك في الأكاديمية</span>
            <span className="num-ltr text-[var(--accent)]">{progressPct}%</span>
          </div>
          <div className="h-2 rounded-full bg-[var(--surface-subtle)] overflow-hidden">
            <div className="h-full bg-[var(--accent)] rounded-full transition-all" style={{ width: `${progressPct}%` }} />
          </div>
        </div>
      </header>

      <div className="grid grid-cols-1 lg:grid-cols-12 gap-6 items-start">
        {/* Curriculum Sidebar */}
        <aside className="lg:col-span-4 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-4 flex flex-col gap-2">
          {lessons.map((l) => {
            const active = l.slug === current.slug;
            const done = completed.includes(l.slug);
            return (
              <button
                key={l.slug}
                type="button"
                onClick={() => selectLesson(l.slug)}
                className={`text-start p-3.5 rounded-2xl border transition-colors cursor-pointer flex items-start gap-2.5 ${
                  active
                    ? 'border-[var(--accent)] bg-[var(--accent-soft)]'
                    : 'border-transparent hover:bg-[var(--surface-subtle)]'
                }`}
              >
                <span className="mt-0.5 flex-shrink-0">
                  {done ? (
                    <CheckCircle2 className="w-4 h-4 text-[var(--good)]" />
                  ) : (
                    <BookOpen className="w-4 h-4 text-[var(--ink-muted)]" />
                  )}
                </span>
                <div>
                  <span className="block text-[11px] font-bold text-[var(--accent)]">{l.trackTitleAr}</span>
                  <strong className="block text-[13.5px] text-[var(--ink)]">{l.titleAr}</strong>
                </div>
              </button>
            );
          })}
        </aside>

        {/* Lesson Content */}
        <article className="lg:col-span-8 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm">
          <span className="text-[12.5px] font-bold text-[var(--accent)]">{current.trackTitleAr}</span>
          <h2 className="text-2xl font-extrabold mt-1 mb-2">{current.titleAr}</h2>
          <p className="text-[15px] text-[var(--ink-secondary)] leading-relaxed mb-5">{current.summaryAr}</p>

          <ul className="space-y-2.5 pr-5 text-[14.5px] text-[var(--ink)] leading-relaxed mb-6">
            {current.bullets.map((b, i) => (
              <li key={i}>{b}</li>
            ))}
          </ul>

          {/* Detailed Sections */}
          {current.sections && current.sections.length > 0 && (
            <div className="mb-6 pt-5 border-t border-[var(--border)] flex flex-col gap-5">
              {current.sections.map((sec, idx) => (
                <section key={idx} className="flex flex-col gap-2">
                  <h3 className="text-[16px] font-extrabold text-[var(--ink)] m-0">{sec.heading}</h3>
                  <p className="text-[14px] text-[var(--ink-secondary)] leading-relaxed m-0">{sec.body}</p>
                  {sec.example && (
                    <div className="p-3.5 rounded-xl bg-[var(--accent-soft)] text-[13.5px] text-[var(--ink)] leading-relaxed border border-[var(--accent)]/25">
                      {sec.example}
                    </div>
                  )}
                </section>
              ))}
            </div>
          )}

          {/* Visual Diagrams */}
          {current.visualKey === 'candlestick_atlas' && <CandlestickAtlas />}
          {current.visualKey === 'support_resistance' && <SupportResistanceDiagram />}
          {current.visualKey === 'price_channel' && <PriceChannelDiagram />}
          {current.visualKey === 'moving_averages' && (
            <div className="my-5 pt-5 border-t border-[var(--border)] grid grid-cols-1 sm:grid-cols-3 gap-3">
              <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                <span className="num-ltr text-[12px] font-extrabold text-[var(--accent)]">SMA 50 / 200</span>
                <strong className="block text-[14.5px] mt-1 mb-1">المتوسط المتحرك البسيط</strong>
                <p className="text-[12.5px] text-[var(--ink-secondary)] m-0">
                  يعطي وزناً متساوياً لجميع الجلسات. يحدد الاتجاه العام وتقاطع 50 مع 200 (Golden / Death Cross).
                </p>
              </div>
              <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                <span className="num-ltr text-[12px] font-extrabold text-[var(--good)]">EMA 9 / 20</span>
                <strong className="block text-[14.5px] mt-1 mb-1">المتوسط المتحرك الأسي</strong>
                <p className="text-[12.5px] text-[var(--ink-secondary)] m-0">
                  يركز على أحدث الأسعار فيستجيب أسرع لتغيرات السعر، مثالي لتحديد نقاط الدخول والارتداد السريع.
                </p>
              </div>
              <div className="p-4 rounded-2xl bg-[var(--bg)] border border-[var(--border)]">
                <span className="num-ltr text-[12px] font-extrabold text-[var(--gold)]">VWAP</span>
                <strong className="block text-[14.5px] mt-1 mb-1">متوسط السعر المرجح بالحجم</strong>
                <p className="text-[12.5px] text-[var(--ink-secondary)] m-0">
                  يكشف متوسط تكلفة السيولة المؤسسية؛ بقاء السعر فوقه إشارة قوة شرائية حقيقية.
                </p>
              </div>
            </div>
          )}
          {current.visualKey === 'indicators' && <IndicatorsGallery />}
          {current.visualKey === 'shariah_table' && (
            <div className="my-5 pt-5 border-t border-[var(--border)]">
              <h3 className="text-[15.5px] font-extrabold m-0 mb-3">
                جدول مقارنة المعايير الشرعية الخمسة المعتمد في ميزان
              </h3>
              <div className="overflow-x-auto rounded-2xl border border-[var(--border)]">
                <table className="w-full border-collapse text-[12.5px]">
                  <thead>
                    <tr className="bg-[var(--surface-subtle)] border-b border-[var(--border)] text-[var(--ink-muted)]">
                      <th className="py-2.5 px-3 text-start">المعيار</th>
                      <th className="py-2.5 px-3 text-center">إيرادات محرمة</th>
                      <th className="py-2.5 px-3 text-center">قروض ربوية</th>
                      <th className="py-2.5 px-3 text-center">استثمارات محرمة</th>
                      <th className="py-2.5 px-3 text-center">سيولة نقدية</th>
                    </tr>
                  </thead>
                  <tbody>
                    {SHARIAH_STANDARDS.map((s) => (
                      <tr key={s.id} className="border-b border-[var(--border)]">
                        <td className="py-2.5 px-3 font-bold">
                          {s.nameAr}
                          <span className="block text-[11px] text-[var(--ink-muted)]">{s.nameEn}</span>
                        </td>
                        <td className="py-2.5 px-3 text-center num-ltr font-bold text-[var(--accent)]">≤ {s.prohibitedRevenueMax}%</td>
                        <td className="py-2.5 px-3 text-center num-ltr font-bold text-[var(--accent)]">≤ {s.debtMax}%</td>
                        <td className="py-2.5 px-3 text-center num-ltr font-bold text-[var(--accent)]">≤ {s.prohibitedInvestmentsMax}%</td>
                        <td className="py-2.5 px-3 text-center num-ltr font-bold text-[var(--accent)]">≤ {s.cashMax}%</td>
                      </tr>
                    ))}
                    <tr className="bg-[var(--bg)]/60">
                      <td className="py-2.5 px-3 font-bold">
                        فتاوى علماء أفراد
                        <span className="block text-[11px] text-[var(--ink-muted)]">غير معتمد مؤسسياً</span>
                      </td>
                      <td className="py-2.5 px-3 text-center text-[var(--ink-muted)]">—</td>
                      <td className="py-2.5 px-3 text-center num-ltr font-bold text-[var(--gold)]">≤ {SCHOLARS_DEBT_MAX}%</td>
                      <td className="py-2.5 px-3 text-center text-[var(--ink-muted)]">—</td>
                      <td className="py-2.5 px-3 text-center text-[var(--ink-muted)]">—</td>
                    </tr>
                  </tbody>
                </table>
              </div>
            </div>
          )}

          {/* Mini-Quiz (flat divider, zero nested cards) */}
          <div className="mt-7 pt-6 border-t border-[var(--border)]">
            <strong className="block text-[14.5px] mb-3">اختبر فهمك السريع: {current.quiz.question}</strong>
            <div className="flex flex-col gap-2">
              {current.quiz.options.map((opt, idx) => {
                const picked = quizChoice === idx;
                const correct = idx === current.quiz.correctIndex;
                return (
                  <button
                    key={idx}
                    type="button"
                    onClick={() => {
                      setQuizChoice(idx);
                      if (correct) markComplete(current.slug);
                    }}
                    className={`text-start px-4 py-2.5 rounded-xl border text-[13.5px] font-semibold cursor-pointer ${
                      picked
                        ? correct
                          ? 'border-[var(--good)] bg-[var(--good-soft)] text-[var(--good)]'
                          : 'border-[var(--bad)] bg-[var(--bad-soft)] text-[var(--bad)]'
                        : 'border-[var(--border)] bg-[var(--surface)]'
                    }`}
                  >
                    {opt}
                  </button>
                );
              })}
            </div>
          </div>

          <div className="mt-6 pt-5 border-t border-[var(--border)] flex flex-wrap items-center justify-between gap-3">
            <button
              type="button"
              onClick={() => markComplete(current.slug)}
              className="inline-flex items-center gap-1.5 px-4 py-2 rounded-full bg-[var(--accent-soft)] text-[var(--accent)] text-[13px] font-bold cursor-pointer"
            >
              <CheckCircle2 className="w-4 h-4" />
              <span>{completed.includes(current.slug) ? 'مكتمل ✓' : 'تحديد الدرس كمكتمل'}</span>
            </button>

            {current.actionRoute && (
              <Link
                href={current.actionRoute}
                className="inline-flex items-center gap-1.5 px-5 py-2.5 rounded-full bg-[var(--accent)] text-[var(--accent-fg)] text-[13.5px] font-bold no-underline"
              >
                <span>{current.actionLabelAr}</span>
                <ChevronLeft className="w-4 h-4" />
              </Link>
            )}
          </div>
        </article>
      </div>
    </div>
  );
}
