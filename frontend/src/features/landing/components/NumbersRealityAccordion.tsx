'use client';

import React, { useState } from 'react';
import { Num } from '@/components/ui/Num';
import { useAppSettings } from '@/lib/useAppSettings';

interface RealityItem {
  id: string;
  questionAr: React.ReactNode;
  questionEn: React.ReactNode;
  headlineAr: React.ReactNode;
  headlineEn: React.ReactNode;
  bodyAr: React.ReactNode;
  bodyEn: React.ReactNode;
}

const ITEMS: RealityItem[] = [
  {
    id: 'flat-rate',
    questionAr: (
      <>
        «الفايدة <Num>14%</Num> بس»
      </>
    ),
    questionEn: (
      <>
        “It&apos;s only <Num>14%</Num> interest”
      </>
    ),
    headlineAr: (
      <>
        الحقيقة <Num>25.9%</Num> في السنة
      </>
    ),
    headlineEn: (
      <>
        Actually <Num>25.9%</Num> per year
      </>
    ),
    bodyAr: (
      <>
        الـ <Num>14%</Num> دي بتتحسب على المبلغ كله لآخر قسط، حتى بعد ما تسدد
        نصه. المثال على <Num>3</Num> سنين ومصاريف <Num>2%</Num>.
      </>
    ),
    bodyEn: (
      <>
        That <Num>14%</Num> flat rate is charged on the full principal until the
        last installment, even after you&apos;ve paid half back. Example over{' '}
        <Num>3</Num> years with <Num>2%</Num> admin fees.
      </>
    ),
  },
  {
    id: 'rent-waste',
    questionAr: '«الإيجار فلوس ضايعة»',
    questionEn: '“Rent is thrown-away money”',
    headlineAr: (
      <>
        مش دايماً. هنا <Num>4.8%</Num> في السنة
      </>
    ),
    headlineEn: (
      <>
        Not always. Here it&apos;s <Num>4.8%</Num> a year
      </>
    ),
    bodyAr: (
      <>
        شقة بـ <Num>3,000,000</Num> وإيجارها <Num>12,000</Num> في الشهر، يعني{' '}
        <Num>4.8%</Num> من تمنها في السنة. لو فلوسك بتكسب أكتر من{' '}
        <Num>4.8%</Num> زائد زيادة سعر الشقة، الإيجار أوفر. المثال من غير
        الصيانة ومصاريف الشرا وزيادة الإيجار.
      </>
    ),
    bodyEn: (
      <>
        A <Num>3,000,000</Num> EGP flat renting for <Num>12,000</Num>/month is{' '}
        <Num>4.8%</Num> of its price a year. If your money earns more than{' '}
        <Num>4.8%</Num> plus price appreciation, renting costs less. Example
        excludes maintenance, closing fees, and rent increases.
      </>
    ),
  },
  {
    id: 'zero-interest',
    questionAr: '«تقسيط من غير فوايد»',
    questionEn: '“0% interest installments”',
    headlineAr: (
      <>
        الحقيقة <Num>35%</Num> في السنة
      </>
    ),
    headlineEn: (
      <>
        Actually <Num>35%</Num> per year
      </>
    ),
    bodyAr: (
      <>
        مثال: حاجة تمنها كاش <Num>10,000</Num>، وبالقسط <Num>1,000</Num> في
        الشهر لمدة سنة. الـ <Num>2,000</Num> الزيادة هي فايدة باسم تاني.
      </>
    ),
    bodyEn: (
      <>
        Example: an item priced at <Num>10,000</Num> cash, or <Num>1,000</Num>
        /month for a year. The extra <Num>2,000</Num> is interest under another
        name.
      </>
    ),
  },
];

export function NumbersRealityAccordion() {
  const { locale } = useAppSettings();
  const isAr = locale === 'ar';
  const [openIdx, setOpenIdx] = useState<number | null>(0);

  return (
    <section
      id="said"
      className="py-[clamp(72px,8vw,112px)] pb-[clamp(48px,5vw,72px)]"
    >
      <div className="meezan-wrap">
        <h2 className="mb-7 font-heading text-[clamp(34px,3.7vw,54px)] font-semibold leading-[1.35]">
          {isAr
            ? 'الكل بينصحك. الأرقام بتقول إيه؟'
            : 'Everyone has advice. What do the numbers say?'}
        </h2>

        <ul className="m-0 list-none p-0">
          {ITEMS.map((item, idx) => {
            const isOpen = openIdx === idx;
            const qId = `q-${item.id}`;
            const aId = `a-${item.id}`;

            return (
              <li key={item.id} className="border-t-2 border-[#06150F]">
                <button
                  type="button"
                  id={qId}
                  aria-expanded={isOpen}
                  aria-controls={aId}
                  onClick={() => setOpenIdx(isOpen ? null : idx)}
                  className={`flex min-h-[88px] w-full items-center justify-between gap-5 border-0 bg-transparent py-3.5 text-start font-heading text-[clamp(24px,2.6vw,38px)] font-semibold leading-[1.35] transition-colors duration-200 ${
                    isOpen ? 'text-[#0A6B4C]' : 'text-[#06150F]'
                  }`}
                >
                  <span>{isAr ? item.questionAr : item.questionEn}</span>
                  <svg
                    viewBox="0 0 24 24"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="2"
                    strokeLinecap="round"
                    aria-hidden="true"
                    className="h-8 w-8 shrink-0"
                  >
                    <path className="landing-acc-vbar" d="M12 5v14" />
                    <path d="M5 12h14" />
                  </svg>
                </button>

                <div
                  id={aId}
                  role="region"
                  aria-labelledby={qId}
                  className={`landing-acc-panel ${isOpen ? 'on' : ''}`}
                >
                  <div>
                    <div className="grid grid-cols-1 gap-x-16 gap-y-2.5 pb-7 sm:grid-cols-2">
                      <b className="font-heading text-[clamp(26px,3vw,44px)] font-semibold leading-[1.35]">
                        {isAr ? item.headlineAr : item.headlineEn}
                      </b>
                      <p className="text-[#33433B]">
                        {isAr ? item.bodyAr : item.bodyEn}
                      </p>
                    </div>
                  </div>
                </div>
              </li>
            );
          })}
        </ul>
      </div>
    </section>
  );
}
