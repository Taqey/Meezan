import { Injectable } from '@angular/core';
import gsap from 'gsap';

@Injectable({ providedIn: 'root' })
export class MotionEngineService {
  get reduced(): boolean {
    return typeof window !== 'undefined'
      && typeof window.matchMedia === 'function'
      && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  }

  /**
   * 60fps route enter transition (GPU-only transform + opacity, zero blur).
   */
  pageEnter(el: HTMLElement | null): void {
    if (!el || this.reduced) return;
    gsap.killTweensOf(el);
    gsap.fromTo(
      el,
      { opacity: 0, y: 10 },
      { opacity: 1, y: 0, duration: 0.28, ease: 'power2.out', force3D: true, clearProps: 'transform,opacity' }
    );
  }

  /**
   * Tasteskill 2.5.1 Hero Word-Mask Entrance:
   * H1 lines rise out of overflow masks (700ms, 80ms stagger), followed by lead/CTAs/cockpit.
   * Runs once on load; content remains readable at rest under reduced motion.
   */
  heroWordMaskEntrance(container: HTMLElement | null): void {
    if (!container || this.reduced) return;

    const lines = container.querySelectorAll('.h1-mask-line');
    if (lines.length) {
      gsap.killTweensOf(lines);
      gsap.fromTo(
        lines,
        { yPercent: 108 },
        {
          yPercent: 0,
          duration: 0.7,
          stagger: 0.08,
          ease: 'power3.out',
          force3D: true,
          clearProps: 'transform'
        }
      );
    }

    const followItems = container.querySelectorAll('[data-hero-item]');
    if (followItems.length) {
      gsap.killTweensOf(followItems);
      gsap.fromTo(
        followItems,
        { opacity: 0, y: 12 },
        {
          opacity: 1,
          y: 0,
          duration: 0.52,
          delay: 0.14,
          stagger: 0.06,
          ease: 'power3.out',
          force3D: true,
          clearProps: 'transform,opacity'
        }
      );
    }
  }

  /**
   * The Dealt Moment (Orvante-inspired):
   * Native 60fps scroll-lit manifesto — illuminates words progressively as user scrolls,
   * throttled via requestAnimationFrame with zero scroll-jacking.
   */
  initScrollLitManifesto(section: HTMLElement | null): () => void {
    if (!section) return () => {};
    const words = Array.from(section.querySelectorAll<HTMLElement>('.manifesto-word'));
    if (!words.length) return () => {};

    if (this.reduced || typeof window === 'undefined') {
      words.forEach((w) => w.classList.add('lit'));
      return () => {};
    }

    let rafId = 0;
    const update = () => {
      rafId = 0;
      const rect = section.getBoundingClientRect();
      const vh = window.innerHeight || 900;
      // Progress from 0 when section top hits 82% vh to 1 when section bottom reaches 35% vh
      const start = vh * 0.82;
      const end = vh * 0.35;
      const span = Math.max(1, rect.height + (start - end));
      const raw = (start - rect.top) / span;
      const progress = Math.max(0, Math.min(1, raw));
      const litCount = Math.round(progress * words.length);

      for (let i = 0; i < words.length; i++) {
        if (i < litCount) {
          words[i].classList.add('lit');
        } else {
          words[i].classList.remove('lit');
        }
      }
    };

    const onScroll = () => {
      if (!rafId) {
        rafId = requestAnimationFrame(update);
      }
    };

    update();
    window.addEventListener('scroll', onScroll, { passive: true });
    window.addEventListener('resize', onScroll, { passive: true });

    return () => {
      if (rafId) cancelAnimationFrame(rafId);
      window.removeEventListener('scroll', onScroll);
      window.removeEventListener('resize', onScroll);
    };
  }

  staggerRows(container: HTMLElement | null, selector = '[data-row-item]'): void {
    if (!container || this.reduced) return;
    const rows = container.querySelectorAll(selector);
    if (!rows.length) return;
    gsap.killTweensOf(rows);
    gsap.fromTo(
      rows,
      { opacity: 0, y: 10 },
      { opacity: 1, y: 0, duration: 0.3, stagger: 0.025, ease: 'power2.out', force3D: true, clearProps: 'transform,opacity' }
    );
  }
}
