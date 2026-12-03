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
      { opacity: 0, y: 12 },
      { opacity: 1, y: 0, duration: 0.34, ease: 'power2.out', force3D: true, clearProps: 'transform,opacity' }
    );
  }

  /**
   * Staggered hero entrance for [data-hero-item] elements.
   */
  heroChoreography(container: HTMLElement | null): void {
    if (!container || this.reduced) return;
    const items = container.querySelectorAll('[data-hero-item]');
    if (!items.length) return;
    gsap.killTweensOf(items);
    gsap.fromTo(
      items,
      { opacity: 0, y: 18 },
      { opacity: 1, y: 0, duration: 0.52, stagger: 0.07, ease: 'power3.out', force3D: true, clearProps: 'transform,opacity' }
    );
  }

  /**
   * Lightweight IntersectionObserver reveals for [data-reveal] blocks — zero scroll-jacking.
   */
  observeReveals(container: HTMLElement | null): () => void {
    if (!container || this.reduced || typeof IntersectionObserver === 'undefined') {
      return () => {};
    }
    const nodes = Array.from(container.querySelectorAll<HTMLElement>('[data-reveal]'));
    if (!nodes.length) return () => {};

    nodes.forEach((n) => {
      n.style.opacity = '0';
      n.style.transform = 'translate3d(0, 18px, 0)';
    });

    const io = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (!entry.isIntersecting) return;
          const el = entry.target as HTMLElement;
          gsap.to(el, {
            opacity: 1,
            y: 0,
            duration: 0.48,
            ease: 'power2.out',
            force3D: true,
            clearProps: 'transform,opacity'
          });
          io.unobserve(el);
        });
      },
      { threshold: 0.12, rootMargin: '0px 0px -40px 0px' }
    );

    nodes.forEach((n) => io.observe(n));
    return () => io.disconnect();
  }

  staggerRows(container: HTMLElement | null, selector = '[data-row-item]'): void {
    if (!container || this.reduced) return;
    const rows = container.querySelectorAll(selector);
    if (!rows.length) return;
    gsap.killTweensOf(rows);
    gsap.fromTo(
      rows,
      { opacity: 0, y: 10 },
      { opacity: 1, y: 0, duration: 0.34, stagger: 0.03, ease: 'power2.out', force3D: true, clearProps: 'transform,opacity' }
    );
  }
}
