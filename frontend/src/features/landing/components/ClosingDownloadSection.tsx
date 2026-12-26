'use client';

import React from 'react';
import { useAppSettings } from '@/lib/useAppSettings';
import { AssistantPhoneMockup } from './AssistantPhoneMockup';
import { GooglePlayButton } from './GooglePlayButton';

export function ClosingDownloadSection() {
  const { locale } = useAppSettings();
  const isAr = locale === 'ar';

  return (
    <section id="get" className="landing-closing">
      <div className="meezan-wrap grid min-h-[620px] grid-cols-1 items-center gap-10 md:grid-cols-[1.15fr_1fr] md:gap-12">
        <div className="pt-14 md:py-16">
          <h2 className="font-heading text-[clamp(44px,5.6vw,84px)] font-semibold leading-[1.3]">
            {isAr ? (
              <>
                <span>المرتب الجاي</span>
                <span>بخطة.</span>
              </>
            ) : (
              <>
                <span>Next paycheck,</span>
                <span>with a plan.</span>
              </>
            )}
          </h2>

          <p className="landing-lead">
            {isAr
              ? 'شهر بشهر، هتعرف فلوسك تروح فين، وتبدأ تستثمر امتى.'
              : 'Month by month, know where your money goes and when to start investing.'}
          </p>

          <div className="mt-8">
            <GooglePlayButton />
          </div>
        </div>

        <div className="landing-shot py-12">
          <AssistantPhoneMockup />
        </div>
      </div>
    </section>
  );
}
