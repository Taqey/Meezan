import { AfterViewInit, Component, ElementRef, OnDestroy, ViewChild } from '@angular/core';

@Component({
  selector: 'app-hero-canvas',
  standalone: true,
  template: `<canvas #canvas class="hero-bg-canvas" aria-hidden="true"></canvas>`,
  styles: [`
    :host {
      position: absolute;
      inset: 0;
      pointer-events: none;
      overflow: hidden;
      z-index: 0;
    }
    .hero-bg-canvas {
      width: 100%;
      height: 100%;
      display: block;
    }
  `]
})
export class HeroCanvasComponent implements AfterViewInit, OnDestroy {
  @ViewChild('canvas', { static: true }) canvasRef!: ElementRef<HTMLCanvasElement>;

  private rafId: number | null = null;
  private pointerX = 0.5;
  private pointerY = 0.5;
  private moveHandler: ((e: PointerEvent) => void) | null = null;
  private resizeHandler: (() => void) | null = null;

  ngAfterViewInit(): void {
    if (typeof window === 'undefined') return;
    if (window.matchMedia?.('(prefers-reduced-motion: reduce)').matches) return;

    const canvas = this.canvasRef.nativeElement;
    const ctx = canvas.getContext('2d');
    if (!ctx) return;

    const resize = () => {
      const rect = canvas.getBoundingClientRect();
      const dpr = Math.min(window.devicePixelRatio || 1, 2);
      canvas.width = Math.max(1, Math.floor(rect.width * dpr));
      canvas.height = Math.max(1, Math.floor(rect.height * dpr));
      ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    };
    resize();

    this.resizeHandler = resize;
    window.addEventListener('resize', resize, { passive: true });

    this.moveHandler = (e: PointerEvent) => {
      const rect = canvas.getBoundingClientRect();
      if (rect.width > 0 && rect.height > 0) {
        this.pointerX = (e.clientX - rect.left) / rect.width;
        this.pointerY = (e.clientY - rect.top) / rect.height;
      }
    };
    window.addEventListener('pointermove', this.moveHandler, { passive: true });

    let t = 0;
    const draw = () => {
      t += 0.014;
      const w = canvas.clientWidth;
      const h = canvas.clientHeight;
      ctx.clearRect(0, 0, w, h);

      const isDark = document.documentElement.getAttribute('data-theme') === 'dark';
      const lineStroke = isDark ? 'rgba(16, 185, 129, 0.14)' : 'rgba(0, 135, 90, 0.10)';
      const nodeFill = isDark ? 'rgba(16, 185, 129, 0.28)' : 'rgba(0, 135, 90, 0.22)';

      // 3 subtle 60fps equilibrium sine waves responding smoothly to pointer
      const shiftX = (this.pointerX - 0.5) * 40;
      const shiftY = (this.pointerY - 0.5) * 24;

      for (let layer = 0; layer < 3; layer++) {
        ctx.beginPath();
        ctx.strokeStyle = lineStroke;
        ctx.lineWidth = layer === 0 ? 1.6 : 1;
        const baseY = h * (0.36 + layer * 0.18) + shiftY * (layer * 0.35);
        const amp = 16 + layer * 8;
        const freq = 0.0045 + layer * 0.0012;

        for (let x = 0; x <= w; x += 24) {
          const y = baseY + Math.sin(x * freq + t + layer * 1.4 + shiftX * 0.02) * amp;
          if (x === 0) ctx.moveTo(x, y);
          else ctx.lineTo(x, y);
        }
        ctx.stroke();
      }

      // Subtle floating precision nodes
      ctx.fillStyle = nodeFill;
      for (let i = 0; i < 6; i++) {
        const nx = ((w / 6) * (i + 0.5) + Math.sin(t * 0.7 + i) * 18 + shiftX * 0.4);
        const ny = h * (0.28 + ((i % 3) * 0.22)) + Math.cos(t * 0.9 + i) * 12;
        ctx.beginPath();
        ctx.arc(nx, ny, 2.5, 0, Math.PI * 2);
        ctx.fill();
      }

      this.rafId = requestAnimationFrame(draw);
    };

    this.rafId = requestAnimationFrame(draw);
  }

  ngOnDestroy(): void {
    if (this.rafId !== null) {
      cancelAnimationFrame(this.rafId);
      this.rafId = null;
    }
    if (this.moveHandler) {
      window.removeEventListener('pointermove', this.moveHandler);
      this.moveHandler = null;
    }
    if (this.resizeHandler) {
      window.removeEventListener('resize', this.resizeHandler);
      this.resizeHandler = null;
    }
  }
}
