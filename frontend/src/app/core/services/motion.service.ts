import { Injectable } from '@angular/core';
import gsap from 'gsap';

@Injectable({
  providedIn: 'root'
})
export class MotionService {
  get prefersReducedMotion(): boolean {
    if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
      return false;
    }
    return window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  }

  /**
   * 60fps route transition on main view container.
   * Uses GPU-composited opacity + translateY only (zero scroll hijacking, zero blur).
   */
  animatePageEnter(el: HTMLElement | null): void {
    if (!el || this.prefersReducedMotion) return;
    gsap.killTweensOf(el);
    gsap.fromTo(
      el,
      { opacity: 0, y: 12 },
      {
        opacity: 1,
        y: 0,
        duration: 0.32,
        ease: 'power2.out',
        force3D: true,
        clearProps: 'transform,opacity'
      }
    );
  }

  animateHeroEntrance(container: HTMLElement | null): void {
    if (!container || this.prefersReducedMotion) return;
    const targets = container.querySelectorAll('.gsap-hero-item');
    if (!targets.length) return;

    gsap.killTweensOf(targets);
    gsap.fromTo(
      targets,
      { opacity: 0, y: 16 },
      {
        opacity: 1,
        y: 0,
        duration: 0.45,
        stagger: 0.06,
        ease: 'power2.out',
        force3D: true,
        clearProps: 'transform,opacity'
      }
    );
  }

  animateNumberLineBars(container: HTMLElement | null): void {
    if (!container || this.prefersReducedMotion) return;
    const bars = container.querySelectorAll('.nl-bar span, .nl-seg');
    if (!bars.length) return;

    gsap.killTweensOf(bars);
    gsap.fromTo(
      bars,
      { scaleX: 0, transformOrigin: 'right center' },
      {
        scaleX: 1,
        duration: 0.65,
        stagger: 0.05,
        ease: 'power3.out',
        force3D: true,
        clearProps: 'transform'
      }
    );
  }

  animateStaggerCards(container: HTMLElement | null, selector = '.mz-stagger-item'): void {
    if (!container || this.prefersReducedMotion) return;
    const cards = container.querySelectorAll(selector);
    if (!cards.length) return;

    gsap.killTweensOf(cards);
    gsap.fromTo(
      cards,
      { opacity: 0, y: 14 },
      {
        opacity: 1,
        y: 0,
        duration: 0.38,
        stagger: 0.05,
        ease: 'power2.out',
        force3D: true,
        clearProps: 'transform,opacity'
      }
    );
  }

  animateStepTransition(el: HTMLElement | null): void {
    if (!el || this.prefersReducedMotion) return;
    gsap.killTweensOf(el);
    gsap.fromTo(
      el,
      { opacity: 0, y: 10 },
      {
        opacity: 1,
        y: 0,
        duration: 0.28,
        ease: 'power2.out',
        force3D: true,
        clearProps: 'transform,opacity'
      }
    );
  }
}
