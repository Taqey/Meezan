import { AfterViewInit, Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  ArrowLeft,
  ChevronLeft
} from 'lucide-angular';
import { MeezanGatewayService, type OverviewSnapshot } from '../../core/meezan-gateway.service';
import { MotionEngineService } from '../../core/motion-engine.service';

type SimProfile = 'conservative' | 'balanced' | 'growth';

interface SimBucket {
  label: string;
  pct: number;
  amount: number;
  colorClass: string;
}

interface ChartPoint {
  year: number;
  label: string;
  planned: number;
  idle: number;
  x: number;
  y: number;
}

@Component({
  selector: 'app-v2-landing',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, LucideAngularModule],
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.css'
})
export class LandingComponent implements OnInit, AfterViewInit, OnDestroy {
  readonly ArrowLeftIcon = ArrowLeft;
  readonly ChevronLeftIcon = ChevronLeft;

  @ViewChild('manifestoSection') manifestoSection?: ElementRef<HTMLElement>;

  surplus = 25000;
  profile: SimProfile = 'balanced';
  hoveredPoint: ChartPoint | null = null;

  readonly manifestoWords = (
    'الفلوس في مصر مش محتاجة تخمين ولا نصايح عشوائية؛ محتاجة خطة واضحة تحسبلك الكاش والقسط والشقة، وتحمي مدخراتك من التضخم بأفضل الصناديق الشرعية.'
  ).split(' ');

  overview: OverviewSnapshot = {
    totalFunds: 172,
    shariahFunds: 31,
    totalStocks: 261,
    shariahStocks: 176,
    totalIndices: 8,
    topFunds: [],
    indices: []
  };

  private stopManifesto: (() => void) | null = null;

  constructor(
    private readonly gateway: MeezanGatewayService,
    private readonly motion: MotionEngineService,
    private readonly host: ElementRef<HTMLElement>
  ) {}

  ngOnInit(): void {
    this.gateway.getOverview().subscribe({
      next: (snap) => {
        this.overview = snap;
      },
      error: () => {}
    });
  }

  ngAfterViewInit(): void {
    this.motion.heroWordMaskEntrance(this.host.nativeElement);
    this.stopManifesto = this.motion.initScrollLitManifesto(this.manifestoSection?.nativeElement ?? null);
  }

  ngOnDestroy(): void {
    this.stopManifesto?.();
  }

  setProfile(p: SimProfile): void {
    this.profile = p;
  }

  get buckets(): SimBucket[] {
    const weights: Record<SimProfile, { eq: number; fi: number; gold: number; cash: number }> = {
      conservative: { eq: 15, fi: 50, gold: 20, cash: 15 },
      balanced: { eq: 40, fi: 30, gold: 20, cash: 10 },
      growth: { eq: 60, fi: 15, gold: 15, cash: 10 }
    };
    const w = weights[this.profile];
    return [
      { label: 'أسهم شرعية', pct: w.eq, amount: Math.round((this.surplus * w.eq) / 100), colorClass: 'seg-eq' },
      { label: 'نقدي وعائد يومي', pct: w.fi, amount: Math.round((this.surplus * w.fi) / 100), colorClass: 'seg-fi' },
      { label: 'ذهب وتحوط', pct: w.gold, amount: Math.round((this.surplus * w.gold) / 100), colorClass: 'seg-gold' },
      { label: 'طوارئ', pct: w.cash, amount: Math.round((this.surplus * w.cash) / 100), colorClass: 'seg-cash' }
    ];
  }

  get annualRate(): number {
    return this.profile === 'growth' ? 0.28 : this.profile === 'balanced' ? 0.25 : 0.22;
  }

  get chartPoints(): ChartPoint[] {
    const annual = this.surplus * 12;
    const pts: Array<{ year: number; label: string; planned: number; idle: number }> = [];
    let acc = 0;
    for (let y = 1; y <= 5; y++) {
      acc = (acc + annual) * (1 + this.annualRate);
      const idle = Math.round(annual * y * Math.pow(0.84, y));
      pts.push({ year: y, label: `سنة ${y}`, planned: Math.round(acc), idle });
    }
    const maxVal = Math.max(1, pts[pts.length - 1].planned);
    return pts.map((p, idx) => ({
      ...p,
      x: 16 + idx * 67,
      y: 74 - Math.round((p.planned / maxVal) * 58)
    }));
  }

  get chartLinePath(): string {
    return this.chartPoints.map((p, i) => `${i === 0 ? 'M' : 'L'} ${p.x} ${p.y}`).join(' ');
  }

  get chartAreaPath(): string {
    const pts = this.chartPoints;
    if (!pts.length) return '';
    return `${this.chartLinePath} L ${pts[pts.length - 1].x} 82 L ${pts[0].x} 82 Z`;
  }

  get plannedPortfolio5Y(): number {
    const pts = this.chartPoints;
    return pts.length ? pts[pts.length - 1].planned : 0;
  }

  get idleCash5Y(): number {
    const pts = this.chartPoints;
    return pts.length ? pts[pts.length - 1].idle : 0;
  }
}
