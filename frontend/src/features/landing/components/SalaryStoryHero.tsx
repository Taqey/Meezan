'use client';

import React, { useCallback, useEffect, useRef, useState } from 'react';
import { Num } from '@/components/ui/Num';
import { SiteHeader } from '@/components/ui/SiteHeader';
import { useAppSettings } from '@/lib/useAppSettings';
import { GooglePlayButton } from './GooglePlayButton';
import { HomePhoneMockup } from './HomePhoneMockup';

type QueueItem = [() => void, number];

const BALANCES = [32000, 16000, 7000, -3000] as const;

function formatBalance(val: number): string {
  return (val < 0 ? '−' : '') + Math.abs(Math.round(val)).toLocaleString('en-US');
}

export function SalaryStoryHero() {
  const { locale } = useAppSettings();
  const isAr = locale === 'ar';

  const [step, setStep] = useState<number>(0);
  const [visibleMsgs, setVisibleMsgs] = useState<boolean[]>([
    false,
    false,
    false,
    false,
  ]);
  const [balanceText, setBalanceText] = useState<string>('32,000');
  const [isCut, setIsCut] = useState<boolean>(false);
  const [isHeld, setIsHeld] = useState<boolean>(false);
  const [isUserPaused, setIsUserPaused] = useState<boolean>(false);
  const [isStill, setIsStill] = useState<boolean>(false);

  const heroRef = useRef<HTMLElement | null>(null);
  const titleRef = useRef<HTMLHeadingElement | null>(null);
  const skipRef = useRef<HTMLButtonElement | null>(null);
  const yesRef = useRef<HTMLButtonElement | null>(null);

  const queueRef = useRef<QueueItem[]>([]);
  const timerRef = useRef<number | null>(null);
  const startTimeRef = useRef<number>(0);
  const rafRef = useRef<number>(0);
  const currentValRef = useRef<number>(32000);
  const holdSetRef = useRef<Set<string>>(new Set());
  const stepRef = useRef<number>(0);
  const reducedMotionRef = useRef<boolean>(false);

  const focusTitle = useCallback(() => {
    let attempts = 0;
    const go = () => {
      if (stepRef.current !== 6) return;
      const el = titleRef.current;
      if (!el) return;
      if (getComputedStyle(el).visibility === 'visible') {
        el.focus({ preventScroll: true });
      } else if (attempts++ < 150) {
        requestAnimationFrame(go);
      }
    };
    go();
  }, []);

  const animateCount = useCallback((to: number, ms: number) => {
    cancelAnimationFrame(rafRef.current);
    if (reducedMotionRef.current) {
      currentValRef.current = to;
      setBalanceText(formatBalance(to));
      return;
    }
    const from = currentValRef.current;
    const began = performance.now();
    const tick = (now: number) => {
      const p = Math.max(0, Math.min(1, (now - began) / ms));
      const eased = 1 - (1 - p) ** 3;
      currentValRef.current = from + (to - from) * eased;
      setBalanceText(formatBalance(currentValRef.current));
      if (p < 1) {
        rafRef.current = requestAnimationFrame(tick);
      }
    };
    rafRef.current = requestAnimationFrame(tick);
  }, []);

  const runQueue = useCallback(() => {
    if (timerRef.current !== null) {
      window.clearTimeout(timerRef.current);
      timerRef.current = null;
    }
    if (queueRef.current.length === 0 || holdSetRef.current.size > 0) return;

    startTimeRef.current = performance.now();
    const delay = queueRef.current[0][1];
    timerRef.current = window.setTimeout(() => {
      timerRef.current = null;
      const item = queueRef.current.shift();
      if (item) {
        item[0]();
        runQueue();
      }
    }, delay);
  }, []);

  const setWait = useCallback(
    (key: string, on: boolean) => {
      const wasHeld = holdSetRef.current.size > 0;
      if (on) {
        holdSetRef.current.add(key);
      } else {
        holdSetRef.current.delete(key);
      }
      const nowHeld = holdSetRef.current.size > 0;
      setIsHeld(nowHeld);

      if (!wasHeld && nowHeld && queueRef.current.length > 0 && timerRef.current !== null) {
        window.clearTimeout(timerRef.current);
        timerRef.current = null;
        queueRef.current[0][1] = Math.max(
          0,
          queueRef.current[0][1] - (performance.now() - startTimeRef.current)
        );
      } else if (wasHeld && !nowHeld) {
        runQueue();
      }
    },
    [runQueue]
  );

  const clearPlayback = useCallback(() => {
    if (timerRef.current !== null) {
      window.clearTimeout(timerRef.current);
      timerRef.current = null;
    }
    queueRef.current = [];
    cancelAnimationFrame(rafRef.current);
    setWait('user', false);
    setIsUserPaused(false);
    setWait('yes', false);
  }, [setWait]);

  const applyStep = useCallback(
    (s: number) => {
      const active = document.activeElement;
      const hadControlFocus =
        active === yesRef.current ||
        (skipRef.current?.parentElement?.contains(active) ?? false);

      stepRef.current = s;
      setStep(s);

      if (s < 4) {
        setVisibleMsgs((prev) => {
          const next = [...prev];
          next[s] = true;
          return next;
        });
        if (s > 0) {
          animateCount(BALANCES[s], 800);
        }
      }

      if (s === 6 && hadControlFocus) {
        focusTitle();
      }
    },
    [animateCount, focusTitle]
  );

  const handleTurn = useCallback(() => {
    if (document.activeElement === yesRef.current) {
      skipRef.current?.focus({ preventScroll: true });
    }
    clearPlayback();
    applyStep(5);
    queueRef.current = [[() => applyStep(6), 3000]];
    runQueue();
  }, [applyStep, clearPlayback, runQueue]);

  const handleEnd = useCallback(() => {
    clearPlayback();
    applyStep(6);
    focusTitle();
  }, [applyStep, clearPlayback, focusTitle]);

  const startStory = useCallback(() => {
    clearPlayback();
    currentValRef.current = 32000;
    setBalanceText(formatBalance(32000));
    setVisibleMsgs([false, false, false, false]);
    setIsCut(true);
    stepRef.current = 0;
    setStep(0);

    const rm = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    reducedMotionRef.current = rm;
    setIsStill(rm);

    requestAnimationFrame(() => {
      setIsCut(false);
      if (rm) {
        setVisibleMsgs([true, true, true, true]);
        currentValRef.current = BALANCES[3];
        setBalanceText(formatBalance(BALANCES[3]));
        stepRef.current = 3;
        setStep(3);
        return;
      }

      const steps: Array<[number, number]> = [
        [0, 250],
        [1, 1250],
        [2, 1100],
        [3, 1100],
        [4, 2300],
      ];
      queueRef.current = steps.map(([s, delay]) => [() => applyStep(s), delay]);
      queueRef.current.push([handleTurn, 2500]);
      runQueue();
    });
  }, [applyStep, clearPlayback, handleTurn, runQueue]);

  const handleTogglePause = useCallback(() => {
    const nextPaused = !holdSetRef.current.has('user');
    setWait('user', nextPaused);
    setIsUserPaused(nextPaused);
  }, [setWait]);

  const handleReplay = useCallback(() => {
    startStory();
    skipRef.current?.focus({ preventScroll: true });
  }, [startStory]);

  useEffect(() => {
    const heroEl = heroRef.current;
    if (!heroEl) return;

    const io = new IntersectionObserver(
      (entries) => {
        const latest = entries[entries.length - 1];
        if (latest) {
          setWait('off', !latest.isIntersecting);
        }
      },
      { threshold: 0.2 }
    );
    io.observe(heroEl);

    const onVisibility = () => setWait('tab', document.hidden);
    document.addEventListener('visibilitychange', onVisibility);
    if (document.hidden) {
      setWait('tab', true);
    }

    const startTimer = window.setTimeout(startStory, 80);

    return () => {
      window.clearTimeout(startTimer);
      clearPlayback();
      io.disconnect();
      document.removeEventListener('visibilitychange', onVisibility);
    };
  }, [clearPlayback, setWait, startStory]);

  const messages = isAr
    ? [
        { label: 'مرتبك نزل', value: '+32,000', pay: true },
        { label: 'البيت والأكل', value: '−16,000', pay: false },
        { label: 'أقساط', value: '−9,000', pay: false },
        { label: 'خروجات وأوردرات', value: '−10,000', pay: false },
      ]
    : [
        { label: 'Salary arrived', value: '+32,000', pay: true },
        { label: 'Home & food', value: '−16,000', pay: false },
        { label: 'Installments', value: '−9,000', pay: false },
        { label: 'Outings & orders', value: '−10,000', pay: false },
      ];

  const heroClassName = [
    'landing-hero',
    isCut ? 'cut' : '',
    isHeld ? 'held' : '',
    isStill ? 'still' : '',
  ]
    .filter(Boolean)
    .join(' ');

  return (
    <section ref={heroRef} id="hero" data-s={step} className={heroClassName}>
      <h1 className="sr-only">
        {isAr ? 'ميزان: نفس المرتب، شهر تاني' : 'Meezan: Same salary, a different month'}
      </h1>
      <p className="sr-only">
        {isAr
          ? 'مثال: المرتب 32,000 جنيه. البيت والأكل 16,000، وأقساط 9,000، وخروجات وأوردرات 10,000. الشهر خلص على ناقص 3,000 جنيه. مش محتاج مرتب أكبر، محتاج خطة.'
          : 'Example: Salary 32,000 EGP. Home and food 16,000, installments 9,000, outings and orders 10,000. The month ended at minus 3,000 EGP. You do not need a bigger salary, you need a plan.'}
      </p>

      {/* Animated background fills */}
      <div className="landing-fill landing-fill-green" aria-hidden="true" />
      <div className="landing-fill landing-fill-coral" aria-hidden="true" />
      <div className="landing-fill landing-fill-deep" aria-hidden="true" />
      <div className="landing-fill landing-fill-green2" aria-hidden="true" />

      <SiteHeader
        active="home"
        dark={step === 5}
        hideCta={step === 6}
        onGetAppClick={handleEnd}
      />

      {/* Stage 0–3: Salary drain story */}
      <div className="landing-story" aria-hidden="true">
        <div className="meezan-wrap landing-story-wrap">
          <h2>
            <span>{isAr ? 'المرتب نزل.' : 'Payday arrived.'}</span>
            <span className="landing-where">
              {isAr ? 'راح فين؟' : 'Where did it go?'}
            </span>
          </h2>

          <ul className="landing-msgs m-0 list-none p-0">
            {messages.map((msg, idx) => (
              <li
                key={msg.label}
                className={`landing-msg ${msg.pay ? 'pay' : ''} ${
                  visibleMsgs[idx] ? 'show' : ''
                }`}
              >
                <b>{msg.label}</b>
                <b className="landing-msg-val">
                  <Num>{msg.value}</Num>
                </b>
              </li>
            ))}
          </ul>
        </div>

        <div className="landing-num-display">
          <Num>{balanceText}</Num>
        </div>
      </div>

      {/* Stage 4: Ask */}
      <div className="landing-mid landing-mid-ask">
        <h2 aria-hidden="true">
          <span>{isAr ? 'عايز الحل؟' : 'Want the fix?'}</span>
        </h2>
        <button
          ref={yesRef}
          type="button"
          onClick={handleTurn}
          onFocus={(e) => {
            if (e.currentTarget.matches(':focus-visible')) {
              setWait('yes', true);
            }
          }}
          onBlur={() => setWait('yes', false)}
          aria-label={isAr ? 'وريني الحل' : 'Show me the fix'}
          className="meezan-btn landing-yes-btn"
        >
          <i aria-hidden="true" />
          {isAr ? 'وريني' : 'Show me'}
        </button>
      </div>

      {/* Stage 5: Turn */}
      <div className="landing-mid landing-mid-turn" aria-hidden="true">
        <h2>
          <span>
            {isAr ? 'مش محتاج مرتب أكبر.' : "You don't need a bigger salary."}
          </span>
          <span className="landing-t2">
            {isAr ? 'محتاج خطة.' : 'You need a plan.'}
          </span>
        </h2>
      </div>

      {/* Skip & Pause controls */}
      <div className="landing-ctl">
        <button
          ref={skipRef}
          type="button"
          onClick={handleEnd}
          className="meezan-txt-btn landing-skip-btn"
        >
          {isStill
            ? isAr
              ? 'وريني الحل'
              : 'Show me the fix'
            : isAr
              ? 'تخطّي للأبلكيشن'
              : 'Skip to the app'}
        </button>
        <button
          type="button"
          onClick={handleTogglePause}
          className="meezan-txt-btn landing-pause-btn"
        >
          {isUserPaused
            ? isAr
              ? 'كمّل'
              : 'Resume'
            : isAr
              ? 'وقّف'
              : 'Pause'}
        </button>
      </div>

      {/* Stage 6: Final App Reveal */}
      <div className="landing-app">
        <div className="meezan-wrap landing-app-grid">
          <div className="landing-app-copy">
            <h2 ref={titleRef} id="ttl" tabIndex={-1}>
              {isAr ? (
                <>
                  <span>نفس المرتب.</span>
                  <span>شهر تاني.</span>
                </>
              ) : (
                <>
                  <span>Same salary.</span>
                  <span>Different month.</span>
                </>
              )}
            </h2>

            <p className="landing-lead">
              {isAr
                ? 'نظّم. وفّر. استثمر. ومع ميزان، كل قرار بفلوسك محسوب قبل ما تاخده.'
                : 'Organize. Save. Invest. With Meezan, every money decision is calculated before you make it.'}
            </p>

            <div className="landing-acts">
              <GooglePlayButton />
              <button
                type="button"
                onClick={handleReplay}
                className="meezan-txt-btn min-h-[60px] sm:min-h-[70px]"
              >
                {isAr ? 'شوف الحكاية تاني' : 'Replay story'}
              </button>
            </div>
          </div>

          <div className="landing-shot">
            <HomePhoneMockup />
          </div>
        </div>
      </div>
    </section>
  );
}
