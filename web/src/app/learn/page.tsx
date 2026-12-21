'use client';

import React, { useEffect, useMemo, useState } from 'react';
import dynamic from 'next/dynamic';
import Link from 'next/link';
import { AnimatePresence, motion } from 'framer-motion';
import { BookOpen, CheckCircle2, ChevronDown, ChevronLeft } from 'lucide-react';
import { PageTransition, SNAPPY_SPRING } from '@/components/motion/MeezanMotion';
import { BUILTIN_LESSONS, type LearnLessonItem } from '@/data/learn-curriculum';
import {
  AtrDiagram,
  BollingerDiagram,
  CandleAnatomyDiagram,
  IndicatorsGallery,
  MacdDiagram,
  MovingAveragesDiagram,
  PriceChannelDiagram,
  RsiDiagram,
  StochasticDiagram,
  SupportResistanceDiagram,
  VolumeObvDiagram,
} from '@/components/learn/TechnicalVisuals';
import { ConceptVisualCard, type ConceptVisualKey } from '@/components/learn/ConceptVisuals';

const CandlestickAtlas = dynamic(
  () => import('@/components/learn/TechnicalVisuals').then((m) => m.CandlestickAtlas),
  {
    ssr: false,
    loading: () => (
      <div className="p-6 rounded-2xl bg-[var(--surface)] border border-[var(--border)] text-center text-[13px] text-[var(--ink-muted)]">
        جاري تحميل أطلس الشموع اليابانية...
      </div>
    ),
  }
);
import { apiFetch, unwrapPaginationItems, type PaginatedOrList } from '@/lib/api';
import { useAuth } from '@/context/AuthContext';
import { SCHOLARS_DEBT_MAX, SHARIAH_STANDARDS } from '@/lib/shariah-data';

const LEARN_KEY = 'meezan_completed_lessons';

export default function LearnPage() {
  const { user } = useAuth();
  const [lessons, setLessons] = useState<LearnLessonItem[]>(BUILTIN_LESSONS);
  const [activeSlug, setActiveSlug] = useState<string>(BUILTIN_LESSONS[0].slug);
  const [openTracks, setOpenTracks] = useState<string[]>([BUILTIN_LESSONS[0].trackKey]);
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
        type ApiLesson = {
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
        };
        const apiLessons = await apiFetch<PaginatedOrList<ApiLesson>>('/api/public/learn');
        const list = unwrapPaginationItems<ApiLesson>(apiLessons);
        if (list.length > 0) {
          const custom: LearnLessonItem[] = list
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
    const target = lessons.find((l) => l.slug === slug);
    if (target && !openTracks.includes(target.trackKey)) {
      setOpenTracks((prev) => [...prev, target.trackKey]);
    }
  };

  const toggleTrack = (trackKey: string) => {
    setOpenTracks((prev) =>
      prev.includes(trackKey) ? prev.filter((k) => k !== trackKey) : [...prev, trackKey]
    );
  };

  const trackGroups = useMemo(() => {
    const map = new Map<
      string,
      { trackKey: string; trackTitleAr: string; trackOrder: number; items: LearnLessonItem[] }
    >();
    const sorted = [...lessons].sort(
      (a, b) => a.trackOrder - b.trackOrder || a.lessonOrder - b.lessonOrder
    );
    for (const l of sorted) {
      const existing = map.get(l.trackKey);
      if (existing) {
        existing.items.push(l);
      } else {
        map.set(l.trackKey, {
          trackKey: l.trackKey,
          trackTitleAr: l.trackTitleAr,
          trackOrder: l.trackOrder,
          items: [l],
        });
      }
    }
    return Array.from(map.values());
  }, [lessons]);

  return (
    <PageTransition className="max-w-[1240px] mx-auto px-4 sm:px-6 py-9">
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
        {/* Curriculum Track Accordion Sidebar */}
        <aside className="lg:col-span-4 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-4 flex flex-col gap-2">
          {trackGroups.map((group) => {
            const isOpen = openTracks.includes(group.trackKey);
            const doneCount = group.items.filter((i) => completed.includes(i.slug)).length;
            const hasActive = group.items.some((i) => i.slug === current.slug);

            return (
              <div
                key={group.trackKey}
                className={`rounded-2xl border overflow-hidden ${
                  hasActive ? 'border-[var(--accent)]/50 bg-[var(--bg)]/50' : 'border-[var(--border)] bg-[var(--bg)]/30'
                }`}
              >
                <button
                  type="button"
                  onClick={() => toggleTrack(group.trackKey)}
                  className="w-full p-3.5 text-start flex items-center justify-between gap-2 cursor-pointer hover:bg-[var(--surface-subtle)] transition-colors"
                >
                  <div className="min-w-0">
                    <strong className="block text-[13.5px] font-extrabold text-[var(--ink)]">
                      {group.trackTitleAr}
                    </strong>
                    <span className="text-[11.5px] text-[var(--ink-muted)] num-ltr">
                      {group.items.length} {group.items.length === 1 ? 'درس' : 'دروس'} · {doneCount}/{group.items.length} مكتمل
                    </span>
                  </div>
                  <ChevronDown
                    className={`w-4 h-4 shrink-0 text-[var(--ink-muted)] transition-transform ${
                      isOpen ? 'rotate-180' : ''
                    }`}
                  />
                </button>

                {isOpen && (
                  <div className="px-2 pb-2 pt-1 border-t border-[var(--border)] flex flex-col gap-1">
                    {group.items.map((l, idx) => {
                      const active = l.slug === current.slug;
                      const done = completed.includes(l.slug);
                      return (
                        <button
                          key={l.slug}
                          type="button"
                          onClick={() => selectLesson(l.slug)}
                          className={`text-start p-2.5 rounded-xl border transition-colors cursor-pointer flex items-start gap-2 ${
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
                            <span className="block text-[11px] font-bold text-[var(--accent)]">
                              الدرس {idx + 1}
                            </span>
                            <strong className="block text-[13px] text-[var(--ink)] leading-snug">
                              {l.titleAr}
                            </strong>
                          </div>
                        </button>
                      );
                    })}
                  </div>
                )}
              </div>
            );
          })}
        </aside>

        {/* Lesson Content */}
        <article className="lg:col-span-8 rounded-3xl bg-[var(--surface)] border border-[var(--border)] p-6 sm:p-8 shadow-sm">
          <AnimatePresence mode="wait">
          <motion.div
            key={current.slug}
            initial={{ opacity: 0, y: 10 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -8 }}
            transition={{ duration: 0.22, ease: [0.22, 1, 0.36, 1] }}
          >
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
          {current.visualKey === 'candle_anatomy' && <CandleAnatomyDiagram />}
          {current.visualKey === 'candles_bullish' && <CandlestickAtlas fixedCategory="bullish" />}
          {current.visualKey === 'candles_bearish' && <CandlestickAtlas fixedCategory="bearish" />}
          {current.visualKey === 'candles_neutral' && <CandlestickAtlas fixedCategory="neutral" />}
          {current.visualKey === 'candlestick_atlas' && <CandlestickAtlas />}
          {current.visualKey === 'support_resistance' && <SupportResistanceDiagram />}
          {current.visualKey === 'price_channel' && <PriceChannelDiagram />}
          {current.visualKey === 'moving_averages' && <MovingAveragesDiagram />}
          {current.visualKey === 'indicators' && <IndicatorsGallery />}
          {current.visualKey === 'ind_rsi' && <RsiDiagram />}
          {current.visualKey === 'ind_macd' && <MacdDiagram />}
          {current.visualKey === 'ind_stochastic' && <StochasticDiagram />}
          {current.visualKey === 'ind_volume' && <VolumeObvDiagram />}
          {current.visualKey === 'ind_bollinger' && <BollingerDiagram />}
          {current.visualKey === 'ind_atr' && <AtrDiagram />}
          {current.visualKey?.startsWith('concept_') && (
            <ConceptVisualCard visualKey={current.visualKey as ConceptVisualKey} />
          )}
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
                  <motion.button
                    key={idx}
                    type="button"
                    whileHover={{ scale: 1.01 }}
                    whileTap={{ scale: 0.985 }}
                    transition={SNAPPY_SPRING}
                    onClick={() => {
                      setQuizChoice(idx);
                      if (correct) markComplete(current.slug);
                    }}
                    className={`text-start px-4 py-2.5 rounded-xl border text-[13.5px] font-semibold cursor-pointer transition-colors ${
                      picked
                        ? correct
                          ? 'border-[var(--good)] bg-[var(--good-soft)] text-[var(--good)]'
                          : 'border-[var(--bad)] bg-[var(--bad-soft)] text-[var(--bad)]'
                        : 'border-[var(--border)] bg-[var(--surface)] hover:border-[var(--accent)]/40'
                    }`}
                  >
                    {opt}
                  </motion.button>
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
          </motion.div>
          </AnimatePresence>
        </article>
      </div>
    </PageTransition>
  );
}
