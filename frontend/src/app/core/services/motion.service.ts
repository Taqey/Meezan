import { Injectable, OnDestroy } from '@angular/core';
import gsap from 'gsap';
import { ScrollTrigger } from 'gsap/ScrollTrigger';
import Lenis from 'lenis';

gsap.registerPlugin(ScrollTrigger);

@Injectable({
  providedIn: 'root'
})
export class MotionService implements OnDestroy {
  private lenis: Lenis | null = null;
  private tickerCb: ((time: number) => void) | null = null;

  get prefersReducedMotion(): boolean {
    if (typeof window === 'undefined' || typeof window.matchMedia !== 'function') {
      return false;
    }
    return window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  }

  initSmoothScroll(): void {
    if (typeof window === 'undefined' || this.lenis || this.prefersReducedMotion) {
      return;
    }
    this.lenis = new Lenis({
      duration: 1.05,
      easing: (t: number) => Math.min(1, 1.001 - Math.pow(2, -10 * t)),
      smoothWheel: true
    });

    this.lenis.on('scroll', ScrollTrigger.update);
    this.tickerCb = (time: number) => {
      this.lenis?.raf(time * 1000);
    };
    gsap.ticker.add(this.tickerCb);
    gsap.ticker.lagSmoothing(0);
  }

  animateHeroEntrance(container: HTMLElement): void {
    if (this.prefersReducedMotion) return;
    const targets = container.querySelectorAll('.gsap-hero-item');
    if (!targets.length) return;

    gsap.fromTo(
      targets,
      { opacity: 0, y: 22, filter: 'blur(6px)' },
      {
        opacity: 1,
        y: 0,
        filter: 'blur(0px)',
        duration: 0.72,
        stagger: 0.09,
        ease: 'power3.out',
        clearProps: 'filter,transform'
      }
    );
  }

  animateNumberLineBars(container: HTMLElement): void {
    if (this.prefersReducedMotion) return;
    const bars = container.querySelectorAll('.nl-bar span, .nl-seg');
    if (!bars.length) return;

    gsap.fromTo(
      bars,
      { scaleX: 0, transformOrigin: 'right center' },
      {
        scaleX: 1,
        duration: 0.85,
        stagger: 0.07,
        ease: 'power3.out',
        scrollTrigger: {
          trigger: container,
          start: 'top 85%',
          once: true
        }
      }
    );
  }

  animateStaggerCards(container: HTMLElement, selector = '.value-card, .reco-card, .kpi-tile'): void {
    if (this.prefersReducedMotion) return;
    const cards = container.querySelectorAll(selector);
    if (!cards.length) return;

    gsap.fromTo(
      cards,
      { opacity: 0, y: 20 },
      {
        opacity: 1,
        y: 0,
        duration: 0.55,
        stagger: 0.08,
        ease: 'power2.out',
        clearProps: 'transform',
        scrollTrigger: {
          trigger: container,
          start: 'top 86%',
          once: true
        }
      }
    );
  }

  animateStepTransition(el: HTMLElement | null): void {
    if (!el || this.prefersReducedMotion) return;
    gsap.fromTo(
      el,
      { opacity: 0, y: 14 },
      { opacity: 1, y: 0, duration: 0.34, ease: 'power2.out', clearProps: 'transform' }
    );
  }

  ngOnDestroy(): void {
    if (this.tickerCb) {
      gsap.ticker.remove(this.tickerCb);
      this.tickerCb = null;
    }
    this.lenis?.destroy();
    this.lenis = null;
  }
}
