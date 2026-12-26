'use client';

import React from 'react';
import Link from 'next/link';
import { Num } from '@/components/ui/Num';
import { useAppSettings } from '@/lib/useAppSettings';
import { useLandingIndices } from '../hooks/useLandingIndices';

const TRACKS = [
  { num: 1, ar: 'أساسيات الفلوس في مصر', en: 'Money basics in Egypt' },
  { num: 2, ar: 'مدخل للبورصة والصناديق', en: 'Intro to EGX & funds' },
  { num: 3, ar: 'الاستثمار الشرعي', en: 'Shariah investing' },
  { num: 4, ar: 'التحليل الأساسي', en: 'Fundamental analysis' },
  { num: 5, ar: 'التحليل الفني والشموع', en: 'Technical analysis & candles' },
  { num: 6, ar: 'كواليس السوق', en: 'Behind the market' },
];

function formatIndexValue(val: number): string {
  return val.toLocaleString('en-US', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
}

function formatChangePct(pct: number): string {
  const sign = pct > 0 ? '+' : pct < 0 ? '−' : '';
  return `${sign}${Math.abs(pct).toFixed(2)}%`;
}

export function DoorsSection() {
  const { locale } = useAppSettings();
  const isAr = locale === 'ar';
  const { indices, isLive } = useLandingIndices();

  return (
    <section id="doors" className="pb-[clamp(72px,8vw,112px)]">
      <div className="meezan-wrap grid grid-cols-1 gap-6 md:grid-cols-2">
        {/* Door 1: Academy */}
        <Link
          href="/learn"
          id="academy"
          className="landing-door rounded-[36px] bg-[#06281E] p-7 text-white sm:p-9 lg:p-11"
        >
          <div className="flex flex-col gap-6">
            <h2 className="font-heading text-[32px] font-semibold leading-[1.35] sm:text-[38px]">
              {isAr ? 'الأكاديمية' : 'Academy'}
            </h2>

            <p className="text-[18px] leading-[1.65] text-white/90 sm:text-[19px]">
              {isAr
                ? 'اتعلم من الأول، بالعامية وبأمثلة من مصر. مجاناً ومن غير تسجيل.'
                : 'Learn from scratch with real Egyptian examples. Free and no sign-up needed.'}
            </p>

            <ol className="m-0 grid list-none grid-cols-1 gap-x-9 p-0 lg:grid-cols-2">
              {TRACKS.map((track) => (
                <li
                  key={track.num}
                  className="flex min-h-[44px] items-center gap-3.5 text-[17px] font-medium sm:text-[18px]"
                >
                  <span className="w-[18px] font-heading font-semibold text-[#6EE7B7]">
                    <Num>{track.num}</Num>
                  </span>
                  <span>{isAr ? track.ar : track.en}</span>
                </li>
              ))}
            </ol>

            <span className="mt-auto pt-2 text-[19px] font-semibold text-[#6EE7B7]">
              {isAr ? 'ابدأ أول درس ←' : 'Start the first lesson →'}
            </span>
          </div>
        </Link>

        {/* Door 2: Markets */}
        <Link
          href="/markets"
          id="markets"
          className="landing-door rounded-[36px] bg-[#EFF5F1] p-7 text-[#06150F] sm:p-9 lg:p-11"
        >
          <div className="flex flex-col gap-6">
            <h2 className="font-heading text-[32px] font-semibold leading-[1.35] sm:text-[38px]">
              {isAr ? 'الأسواق' : 'Markets'}
            </h2>

            <p className="text-[18px] leading-[1.65] sm:text-[19px]">
              {isAr
                ? 'أسهم وصناديق ومؤشرات، وكل حكم شرعي معاه مصدره.'
                : 'Stocks, mutual funds, and indices — with every Shariah verdict backed by its source.'}
            </p>

            <div>
              {indices.map((ix) => {
                const isNeg = ix.changePct < 0;
                return (
                  <div key={ix.code} className="landing-ix-row">
                    <span>{ix.label}</span>
                    <b className="text-end text-[18px] font-semibold md:text-[22px]">
                      <Num>{formatIndexValue(ix.value)}</Num>
                    </b>
                    <em
                      className={`not-italic text-start font-semibold ${
                        isNeg ? 'text-[#C42A17]' : 'text-[#0A6B4C]'
                      }`}
                    >
                      <Num>{formatChangePct(ix.changePct)}</Num>
                    </em>
                  </div>
                );
              })}

              <div className="border-t border-[#C4D3CB] pt-3 text-[14px] text-[#43534B]">
                {isLive ? (
                  isAr ? (
                    'مباشر من البورصة المصرية'
                  ) : (
                    'Live from the Egyptian Exchange'
                  )
                ) : isAr ? (
                  <>
                    إغلاق <Num>22</Num> ديسمبر <Num>2026</Num>
                  </>
                ) : (
                  <>
                    Close <Num>22</Num> Dec <Num>2026</Num>
                  </>
                )}
              </div>
            </div>

            <span className="mt-auto pt-2 text-[19px] font-semibold text-[#0A6B4C]">
              {isAr ? 'استكشف الأسواق ←' : 'Explore markets →'}
            </span>
          </div>
        </Link>
      </div>
    </section>
  );
}
