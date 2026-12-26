'use client';

import React, { useEffect, useMemo, useState } from 'react';
import Link from 'next/link';
import { BookOpen, CheckCircle2, ChevronLeft } from 'lucide-react';
import { AppPromoBanner } from '@/components/ui/AppPromoBanner';
import { Num } from '@/components/ui/Num';
import { SiteFooter } from '@/components/ui/SiteFooter';
import { SiteHeader } from '@/components/ui/SiteHeader';
import { ACADEMY_LESSONS } from '../data/lessonsData';
import { ACADEMY_TRACKS } from '../data/tracksData';
import type { TrackId } from '../data/types';
import { computeCompletionStats, readCompletedSlugs } from '../lib/learnProgress';

export function AcademyHubView() {
  const [completedSlugs, setCompletedSlugs] = useState<string[]>([]);
  const [selectedTrack, setSelectedTrack] = useState<TrackId | 'all'>('all');

  useEffect(() => {
    setCompletedSlugs(readCompletedSlugs());
  }, []);

  const stats = useMemo(
    () => computeCompletionStats(ACADEMY_LESSONS, completedSlugs),
    [completedSlugs]
  );

  const visibleTracks = useMemo(
    () =>
      selectedTrack === 'all'
        ? ACADEMY_TRACKS
        : ACADEMY_TRACKS.filter((t) => t.id === selectedTrack),
    [selectedTrack]
  );

  const completedSet = useMemo(() => new Set(completedSlugs), [completedSlugs]);

  return (
    <div className="min-h-screen bg-white text-[#06150F]">
      <div className="bg-[#06281E] text-white">
        <SiteHeader active="learn" dark />

        <section className="pb-12 pt-6 sm:pb-16 sm:pt-10">
          <div className="meezan-wrap space-y-8">
            <div className="max-w-3xl space-y-4">
              <p className="font-heading text-[14px] font-semibold text-[#6EE7B7]">
                أكاديمية ميزان · مجانية بالكامل على الويب
              </p>
              <h1 className="font-heading text-[34px] font-semibold leading-tight text-white sm:text-[52px]">
                اتعلم الفلوس من الأول. بالعامية وبأمثلة من مصر.
              </h1>
              <p className="text-[17px] leading-relaxed text-[#C7E2D7] sm:text-[19px]">
                6 مسارات عملية ودروس قصيرة (4 خطوات لكل درس + اختبار سريع) تغطي التضخم، فخاخ
                البنوك، أذون الخزانة، البورصة المصرية، الفرز الشرعي، والتحليل الأساسي والفني.
              </p>
            </div>

            <div className="grid gap-4 md:grid-cols-3">
              <div className="rounded-[24px] border border-white/15 bg-white/8 p-5 md:col-span-2">
                <div className="flex flex-wrap items-center justify-between gap-2 text-[15px]">
                  <span className="font-heading font-semibold text-white">تقدّمك في الأكاديمية</span>
                  <span className="font-semibold text-[#6EE7B7]">
                    <Num>
                      {stats.completed} / {stats.total}
                    </Num>{' '}
                    درس (<Num>{stats.percent}%</Num>)
                  </span>
                </div>
                <div
                  className="mt-3 h-3 overflow-hidden rounded-full bg-white/15"
                  role="progressbar"
                  aria-valuenow={stats.percent}
                  aria-valuemin={0}
                  aria-valuemax={100}
                  aria-label="نسبة إنجاز دروس الأكاديمية"
                >
                  <div
                    className="h-full rounded-full bg-[#10B981] transition-all duration-500"
                    style={{ width: `${stats.percent}%` }}
                  />
                </div>
                <p className="mt-2.5 text-[13px] text-[#B9D9CD]">
                  يُحفظ تقدّمك تلقائياً على جهازك بدون الحاجة لتسجيل حساب.
                </p>
              </div>

              <Link
                href="/learn/glossary"
                className="flex flex-col justify-between rounded-[24px] bg-[#10B981] p-5 text-[#06150F] transition-transform duration-200 hover:-translate-y-0.5"
              >
                <div className="flex items-center justify-between">
                  <span className="font-heading text-[18px] font-semibold">القاموس المالي</span>
                  <BookOpen size={20} aria-hidden="true" />
                </div>
                <p className="mt-2 text-[14px] font-medium leading-snug text-[#06150F]/85">
                  20 مصطلح مالي واستثماري بشرح بسيط ومثال بالجنيه المصري لكل مصطلح.
                </p>
                <span className="mt-3 inline-flex items-center gap-1 font-heading text-[14px] font-semibold">
                  <span>افتح القاموس</span>
                  <ChevronLeft size={16} aria-hidden="true" />
                </span>
              </Link>
            </div>
          </div>
        </section>
      </div>

      <main className="pb-16 pt-8 sm:pt-10">
        <div className="meezan-wrap space-y-10">
          <div
            className="flex gap-2 overflow-x-auto pb-1"
            role="group"
            aria-label="تصفية المسارات التعليمية"
          >
            <button
              type="button"
              onClick={() => setSelectedTrack('all')}
              aria-pressed={selectedTrack === 'all'}
              className={`min-h-[44px] shrink-0 rounded-full px-5 text-[14px] font-semibold transition-colors ${
                selectedTrack === 'all'
                  ? 'bg-[#06281E] text-white'
                  : 'bg-[#EFF5F1] text-[#06150F] hover:bg-[#E2ECE6]'
              }`}
            >
              كل المسارات (6)
            </button>
            {ACADEMY_TRACKS.map((track) => {
              const active = selectedTrack === track.id;
              return (
                <button
                  key={track.id}
                  type="button"
                  onClick={() => setSelectedTrack(track.id)}
                  aria-pressed={active}
                  className={`min-h-[44px] shrink-0 rounded-full px-5 text-[14px] font-semibold transition-colors ${
                    active
                      ? 'bg-[#06281E] text-white'
                      : 'bg-[#EFF5F1] text-[#06150F] hover:bg-[#E2ECE6]'
                  }`}
                >
                  {track.order}. {track.title}
                </button>
              );
            })}
          </div>

          <div className="space-y-12">
            {visibleTracks.map((track) => {
              const trackLessons = ACADEMY_LESSONS.filter((l) => l.trackId === track.id).sort(
                (a, b) => a.order - b.order
              );
              const trackStat = stats.byTrack[track.id];

              return (
                <section key={track.id} className="space-y-5">
                  <div className="flex flex-col justify-between gap-3 border-b border-[#C4D3CB]/80 pb-4 sm:flex-row sm:items-end">
                    <div className="space-y-1">
                      <div className="flex items-center gap-2 text-[13px] font-semibold text-[#0A6B4C]">
                        <span>المسار {track.order}</span>
                        <span>·</span>
                        <span>{track.levelLabel}</span>
                      </div>
                      <h2 className="font-heading text-[24px] font-semibold text-[#06150F] sm:text-[28px]">
                        {track.title}
                      </h2>
                      <p className="max-w-2xl text-[15px] text-[#06150F]/70">{track.subtitle}</p>
                    </div>
                    <p className="shrink-0 text-[14px] font-semibold text-[#06281E]">
                      مكتمل:{' '}
                      <Num>
                        {trackStat.completed}/{trackStat.total}
                      </Num>
                    </p>
                  </div>

                  <div className="grid gap-4 md:grid-cols-3">
                    {trackLessons.map((lesson) => {
                      const done = completedSet.has(lesson.slug);
                      return (
                        <Link
                          key={lesson.slug}
                          href={`/learn/${lesson.slug}`}
                          className={`group flex flex-col justify-between rounded-[28px] border p-6 transition-all duration-200 hover:-translate-y-0.5 ${
                            done
                              ? 'border-[#10B981]/60 bg-[#EFF5F1]/80'
                              : 'border-[#C4D3CB]/80 bg-white hover:border-[#06281E]/40'
                          }`}
                        >
                          <div className="space-y-3">
                            <div className="flex items-center justify-between gap-2 text-[13px] font-semibold">
                              <span className="text-[#0A6B4C]">
                                4 خطوات · <Num>{lesson.minutes}</Num> دقائق
                              </span>
                              {done && (
                                <span className="inline-flex items-center gap-1 rounded-full bg-[#E6F7F0] px-2.5 py-0.5 text-[12px] text-[#0A6B4C]">
                                  <CheckCircle2 size={14} aria-hidden="true" />
                                  <span>مكتمل</span>
                                </span>
                              )}
                            </div>

                            <h3 className="font-heading text-[19px] font-semibold leading-snug text-[#06150F] group-hover:text-[#0A6B4C]">
                              {lesson.title}
                            </h3>
                            <p className="text-[15px] leading-relaxed text-[#06150F]/70">
                              {lesson.summary}
                            </p>
                          </div>

                          <div className="mt-6 flex items-center justify-between border-t border-[#C4D3CB]/50 pt-4 text-[14px] font-semibold text-[#06281E]">
                            <span>{done ? 'راجع الدرس' : 'ابدأ الدرس'}</span>
                            <ChevronLeft size={18} aria-hidden="true" />
                          </div>
                        </Link>
                      );
                    })}
                  </div>
                </section>
              );
            })}
          </div>

          <AppPromoBanner
            title="جاهز تطبق اللي اتعلمته على مرتبك وأرقامك الحقيقية؟"
            subtitle="تطبيق ميزان بيحسبلك خطتك المالية، صندوق الطوارئ، التكلفة الحقيقية للقروض، ومتابعة مصاريفك اليومية في مكان واحد."
          />
        </div>
      </main>

      <SiteFooter />
    </div>
  );
}
