'use client';

import React, { useEffect, useMemo, useState } from 'react';
import Link from 'next/link';
import { CheckCircle2, ChevronLeft, ChevronRight } from 'lucide-react';
import { AppPromoBanner } from '@/components/ui/AppPromoBanner';
import { Num } from '@/components/ui/Num';
import { SiteFooter } from '@/components/ui/SiteFooter';
import { SiteHeader } from '@/components/ui/SiteHeader';
import { ACADEMY_LESSONS, findLessonBySlug, getLessonsByTrack } from '../data/lessonsData';
import { ACADEMY_TRACKS } from '../data/tracksData';
import {
  markSlugCompleted,
  readCompletedSlugs,
  toggleCompletedSlug,
  writeCompletedSlugs,
} from '../lib/learnProgress';
import { LessonVisualSvg } from './LessonVisualSvg';

export interface LessonReaderViewProps {
  slug: string;
}

const TOTAL_STEPS = 4;

export function LessonReaderView({ slug }: LessonReaderViewProps) {
  const lesson = useMemo(() => findLessonBySlug(slug), [slug]);
  const [step, setStep] = useState(0);
  const [answers, setAnswers] = useState<Record<string, number>>({});
  const [completed, setCompleted] = useState(false);

  useEffect(() => {
    setStep(0);
    setAnswers({});
    const saved = readCompletedSlugs();
    setCompleted(saved.includes(slug));
  }, [slug]);

  const track = useMemo(
    () => (lesson ? ACADEMY_TRACKS.find((t) => t.id === lesson.trackId) : undefined),
    [lesson]
  );

  const nextLesson = useMemo(() => {
    if (!lesson) return undefined;
    const inTrack = getLessonsByTrack(lesson.trackId);
    const idx = inTrack.findIndex((item) => item.slug === lesson.slug);
    if (idx >= 0 && idx + 1 < inTrack.length) return inTrack[idx + 1];
    const globalIdx = ACADEMY_LESSONS.findIndex((item) => item.slug === lesson.slug);
    if (globalIdx >= 0 && globalIdx + 1 < ACADEMY_LESSONS.length) {
      return ACADEMY_LESSONS[globalIdx + 1];
    }
    return undefined;
  }, [lesson]);

  if (!lesson) {
    return (
      <div className="min-h-screen bg-white text-[#06150F]">
        <SiteHeader active="learn" />
        <main className="meezan-wrap py-20 text-center">
          <h1 className="font-heading text-[28px] font-semibold">الدرس غير موجود</h1>
          <p className="mt-3 text-[#06150F]/70">لم نعثر على هذا الدرس في الأكاديمية.</p>
          <Link
            href="/learn"
            className="mt-6 inline-flex min-h-[48px] items-center justify-center rounded-full bg-[#06281E] px-7 font-heading text-[16px] font-semibold text-white"
          >
            العودة إلى الأكاديمية
          </Link>
        </main>
        <SiteFooter />
      </div>
    );
  }

  const stepLabels = [
    lesson.parts[0].stepTitle,
    lesson.parts[1].stepTitle,
    lesson.parts[2].stepTitle,
    'الخلاصة والاختبار',
  ];

  const allQuizAnswered = lesson.quiz.every((q) => answers[q.id] !== undefined);
  const quizScore = lesson.quiz.reduce(
    (sum, q) => sum + (answers[q.id] === q.correctIndex ? 1 : 0),
    0
  );

  const handleSelectOption = (questionId: string, optionIndex: number) => {
    const nextAnswers = { ...answers, [questionId]: optionIndex };
    setAnswers(nextAnswers);
    const finished = lesson.quiz.every((q) => nextAnswers[q.id] !== undefined);
    if (finished && !completed) {
      const updated = markSlugCompleted(readCompletedSlugs(), lesson.slug);
      writeCompletedSlugs(updated);
      setCompleted(true);
    }
  };

  const handleToggleCompleted = () => {
    const updated = toggleCompletedSlug(readCompletedSlugs(), lesson.slug);
    writeCompletedSlugs(updated);
    setCompleted(updated.includes(lesson.slug));
  };

  const currentPart = step < 3 ? lesson.parts[step] : null;
  const progressPct = Math.round(((step + 1) / TOTAL_STEPS) * 100);

  return (
    <div className="min-h-screen bg-white text-[#06150F]">
      <SiteHeader active="learn" />

      <main className="pb-16 pt-6">
        <div className="meezan-wrap max-w-4xl space-y-6">
          <div className="flex flex-wrap items-center justify-between gap-3">
            <Link
              href="/learn"
              className="inline-flex min-h-[42px] items-center gap-1 text-[15px] font-semibold text-[#06150F]/70 hover:text-[#06281E]"
            >
              <ChevronRight size={18} aria-hidden="true" />
              <span>كل دروس الأكاديمية</span>
            </Link>

            <button
              type="button"
              onClick={handleToggleCompleted}
              aria-pressed={completed}
              className={`inline-flex min-h-[42px] items-center gap-2 rounded-full border px-4 text-[14px] font-semibold transition-colors ${
                completed
                  ? 'border-[#10B981] bg-[#E6F7F0] text-[#0A6B4C]'
                  : 'border-[#C4D3CB] bg-[#EFF5F1] text-[#06150F] hover:border-[#06281E]/40'
              }`}
            >
              <CheckCircle2 size={17} aria-hidden="true" />
              <span>{completed ? 'تم إنهاء الدرس' : 'علّمه كمكتمل'}</span>
            </button>
          </div>

          <header className="space-y-3">
            {track && (
              <p className="font-heading text-[14px] font-semibold text-[#0A6B4C]">
                المسار {track.order}: {track.title} · <Num>{lesson.minutes}</Num> دقائق
              </p>
            )}
            <h1 className="font-heading text-[28px] font-semibold leading-snug text-[#06150F] sm:text-[38px]">
              {lesson.title}
            </h1>
            <p className="text-[17px] text-[#06150F]/75">{lesson.summary}</p>
          </header>

          {/* Step Progress Bar */}
          <div className="space-y-3 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1] p-4 sm:p-5">
            <div className="flex items-center justify-between text-[14px] font-semibold text-[#06281E]">
              <span>
                الخطوة <Num>{step + 1}</Num> من <Num>{TOTAL_STEPS}</Num>: {stepLabels[step]}
              </span>
              <Num>{progressPct}%</Num>
            </div>
            <div
              className="h-2.5 overflow-hidden rounded-full bg-white"
              role="progressbar"
              aria-valuenow={progressPct}
              aria-valuemin={0}
              aria-valuemax={100}
            >
              <div
                className="h-full rounded-full bg-[#10B981] transition-all duration-300"
                style={{ width: `${progressPct}%` }}
              />
            </div>
            <div className="grid grid-cols-2 gap-2 pt-1 sm:grid-cols-4">
              {stepLabels.map((label, idx) => {
                const isActive = idx === step;
                const isPast = idx < step;
                return (
                  <button
                    key={label}
                    type="button"
                    onClick={() => setStep(idx)}
                    aria-current={isActive ? 'step' : undefined}
                    className={`min-h-[40px] rounded-[14px] px-3 py-2 text-start text-[13px] font-semibold transition-colors ${
                      isActive
                        ? 'bg-[#06281E] text-white'
                        : isPast
                          ? 'bg-white text-[#0A6B4C]'
                          : 'bg-white/60 text-[#06150F]/65 hover:bg-white'
                    }`}
                  >
                    <Num className="me-1">{idx + 1}.</Num>
                    {label}
                  </button>
                );
              })}
            </div>
          </div>

          {/* Active Step Card */}
          <article className="rounded-[32px] border border-[#C4D3CB]/80 bg-white p-6 sm:p-8">
            {currentPart ? (
              <div className="space-y-6">
                <div className="space-y-2">
                  <span
                    className={`inline-block rounded-full px-3.5 py-1 text-[13px] font-semibold ${
                      currentPart.isTrap
                        ? 'bg-[#FFEBE8] text-[#B42318]'
                        : 'bg-[#EFF5F1] text-[#0A6B4C]'
                    }`}
                  >
                    {currentPart.stepTitle}
                  </span>
                  <h2 className="font-heading text-[23px] font-semibold leading-snug text-[#06150F] sm:text-[28px]">
                    {currentPart.headline}
                  </h2>
                </div>

                <div className="space-y-4 text-[17px] leading-relaxed text-[#06150F]/85">
                  {currentPart.body.map((paragraph, idx) => (
                    <p key={idx}>{paragraph}</p>
                  ))}
                </div>

                {currentPart.highlightLabel && currentPart.highlightValue && (
                  <div className="rounded-[22px] bg-[#06281E] p-5 text-white">
                    <span className="block text-[13px] font-semibold text-[#6EE7B7]">
                      {currentPart.highlightLabel}
                    </span>
                    <p className="mt-1 font-heading text-[22px] font-semibold text-white">
                      {currentPart.highlightValue}
                    </p>
                  </div>
                )}

                {currentPart.showVisual && <LessonVisualSvg visualKey={lesson.visualKey} />}
              </div>
            ) : (
              <div className="space-y-8">
                <div className="space-y-3">
                  <span className="inline-block rounded-full bg-[#E6F7F0] px-3.5 py-1 text-[13px] font-semibold text-[#0A6B4C]">
                    الخلاصة العملية
                  </span>
                  <h2 className="font-heading text-[24px] font-semibold text-[#06150F]">
                    أهم 3 حاجات تفتكرهم من الدرس ده
                  </h2>
                  <ul className="space-y-2.5 pt-1">
                    {lesson.takeaways.map((point, idx) => (
                      <li
                        key={idx}
                        className="flex items-start gap-3 rounded-[18px] bg-[#EFF5F1] px-4 py-3.5 text-[16px] text-[#06150F]"
                      >
                        <span
                          aria-hidden="true"
                          className="mt-0.5 inline-flex h-7 w-7 shrink-0 items-center justify-center rounded-full bg-[#06281E] text-[13px] font-semibold leading-none text-white"
                        >
                          <Num>{idx + 1}</Num>
                        </span>
                        <span className="leading-relaxed">{point}</span>
                      </li>
                    ))}
                  </ul>
                </div>

                <div className="space-y-5 border-t border-[#C4D3CB]/70 pt-6">
                  <div className="flex flex-wrap items-center justify-between gap-2">
                    <h3 className="font-heading text-[20px] font-semibold text-[#06150F]">
                      اختبار سريع (سؤالين للتأكد)
                    </h3>
                    {allQuizAnswered && (
                      <span className="rounded-full bg-[#06281E] px-3.5 py-1 text-[14px] font-semibold text-[#6EE7B7]">
                        نتيجتك: <Num>{quizScore}/2</Num>
                      </span>
                    )}
                  </div>

                  {lesson.quiz.map((q, qIdx) => {
                    const chosen = answers[q.id];
                    const isAnswered = chosen !== undefined;
                    return (
                      <div
                        key={q.id}
                        className="space-y-3 rounded-[24px] border border-[#C4D3CB]/80 bg-[#EFF5F1]/45 p-5"
                      >
                        <p className="font-heading text-[17px] font-semibold text-[#06150F]">
                          <Num className="me-1.5">{qIdx + 1}.</Num>
                          {q.question}
                        </p>
                        <div className="space-y-2">
                          {q.options.map((opt, optIdx) => {
                            const isSelected = chosen === optIdx;
                            const isCorrect = optIdx === q.correctIndex;
                            let btnStyle =
                              'border-[#C4D3CB] bg-white text-[#06150F] hover:border-[#06281E]';
                            if (isAnswered) {
                              if (isCorrect) {
                                btnStyle = 'border-[#10B981] bg-[#E6F7F0] text-[#06281E]';
                              } else if (isSelected && !isCorrect) {
                                btnStyle = 'border-[#FF5B47] bg-[#FFEBE8] text-[#7F1D1D]';
                              } else {
                                btnStyle = 'border-[#C4D3CB]/60 bg-white/70 text-[#06150F]/60';
                              }
                            }
                            return (
                              <button
                                key={optIdx}
                                type="button"
                                onClick={() => handleSelectOption(q.id, optIdx)}
                                className={`flex min-h-[48px] w-full items-center justify-between rounded-[16px] border px-4 py-2.5 text-start text-[15px] font-medium transition-colors ${btnStyle}`}
                              >
                                <span>{opt}</span>
                                {isAnswered && isCorrect && (
                                  <span className="shrink-0 text-[13px] font-semibold text-[#0A6B4C]">
                                    إجابة صحيحة
                                  </span>
                                )}
                              </button>
                            );
                          })}
                        </div>
                        {isAnswered && (
                          <p className="rounded-[14px] bg-white px-4 py-3 text-[14px] text-[#06150F]/80">
                            {q.explanation}
                          </p>
                        )}
                      </div>
                    );
                  })}
                </div>
              </div>
            )}

            {/* Navigation Footer */}
            <div className="mt-8 flex flex-wrap items-center justify-between gap-3 border-t border-[#C4D3CB]/70 pt-6">
              <button
                type="button"
                disabled={step === 0}
                onClick={() => setStep((s) => Math.max(0, s - 1))}
                className="inline-flex min-h-[48px] items-center gap-1.5 rounded-full border border-[#C4D3CB] bg-white px-5 font-heading text-[15px] font-semibold text-[#06150F] transition-colors hover:bg-[#EFF5F1] disabled:cursor-not-allowed disabled:opacity-40"
              >
                <ChevronRight size={18} aria-hidden="true" />
                <span>الخطوة السابقة</span>
              </button>

              {step < TOTAL_STEPS - 1 ? (
                <button
                  type="button"
                  onClick={() => setStep((s) => Math.min(TOTAL_STEPS - 1, s + 1))}
                  className="inline-flex min-h-[48px] items-center gap-1.5 rounded-full bg-[#06281E] px-7 font-heading text-[15px] font-semibold text-white transition-colors hover:bg-[#0A3D2E]"
                >
                  <span>الخطوة التالية</span>
                  <ChevronLeft size={18} aria-hidden="true" />
                </button>
              ) : nextLesson ? (
                <Link
                  href={`/learn/${nextLesson.slug}`}
                  className="inline-flex min-h-[48px] items-center gap-1.5 rounded-full bg-[#10B981] px-7 font-heading text-[15px] font-semibold text-[#06150F] transition-opacity hover:opacity-90"
                >
                  <span>الدرس التالي: {nextLesson.title.split(':')[0]}</span>
                  <ChevronLeft size={18} aria-hidden="true" />
                </Link>
              ) : (
                <Link
                  href="/learn"
                  className="inline-flex min-h-[48px] items-center gap-1.5 rounded-full bg-[#10B981] px-7 font-heading text-[15px] font-semibold text-[#06150F]"
                >
                  <span>العودة لصفحة الأكاديمية</span>
                </Link>
              )}
            </div>
          </article>

          <AppPromoBanner
            title="طبّق الدرس على أرقامك الحقيقية في تطبيق ميزان"
            subtitle="احسب خطتك الشهرية، قارن القروض والشهادات، وتابع الأسهم المتوافقة شرعياً من موبايلك."
          />
        </div>
      </main>

      <SiteFooter />
    </div>
  );
}
