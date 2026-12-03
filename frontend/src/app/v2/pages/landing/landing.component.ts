import { AfterViewInit, Component, ElementRef, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  ArrowLeft,
  ChevronLeft,
  Calculator,
  Building2,
  Flame,
  ShieldCheck,
  TrendingUp,
  PieChart,
  Sparkles,
  Scale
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
  readonly CalculatorIcon = Calculator;
  readonly BuildingIcon = Building2;
  readonly FlameIcon = Flame;
  readonly ShieldCheckIcon = ShieldCheck;
  readonly TrendingUpIcon = TrendingUp;
  readonly PieChartIcon = PieChart;
  readonly SparklesIcon = Sparkles;
  readonly ScaleIcon = Scale;

  surplus = 25000;
  profile: SimProfile = 'balanced';
  overview: OverviewSnapshot = {
    totalFunds: 172,
    shariahFunds: 31,
    totalStocks: 261,
    shariahStocks: 176,
    totalIndices: 8,
    topFunds: [],
    indices: []
  };

  private stopReveals: (() => void) | null = null;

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
    const el = this.host.nativeElement;
    this.motion.heroChoreography(el);
    this.stopReveals = this.motion.observeReveals(el);
  }

  ngOnDestroy(): void {
    this.stopReveals?.();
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
      { label: 'صناديق أسهم شرعية', pct: w.eq, amount: Math.round((this.surplus * w.eq) / 100), colorClass: 'seg-eq' },
      { label: 'صناديق نقدية وعائد يومي', pct: w.fi, amount: Math.round((this.surplus * w.fi) / 100), colorClass: 'seg-fi' },
      { label: 'ذهب وتحوط تضخم', pct: w.gold, amount: Math.round((this.surplus * w.gold) / 100), colorClass: 'seg-gold' },
      { label: 'احتياطي طوارئ', pct: w.cash, amount: Math.round((this.surplus * w.cash) / 100), colorClass: 'seg-cash' }
    ];
  }

  get idleCash5Y(): number {
    // Purchasing power of 100k EGP equivalent after 5 years at ~22% inflation
    return Math.round(this.surplus * 12 * 5 * 0.42);
  }

  get plannedPortfolio5Y(): number {
    // Compounded diversified growth at ~26% nominal annual return
    const annual = this.surplus * 12;
    const r = this.profile === 'growth' ? 0.28 : this.profile === 'balanced' ? 0.25 : 0.22;
    let total = 0;
    for (let y = 0; y < 5; y++) {
      total = (total + annual) * (1 + r);
    }
    return Math.round(total);
  }
}
