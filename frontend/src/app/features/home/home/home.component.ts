import { AfterViewInit, Component, ElementRef, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  ArrowLeft,
  ChevronLeft,
  Compass,
  Calculator,
  Building2,
  PieChart,
  TrendingUp,
  ShieldCheck,
  Sparkles,
  Scale,
  Flame
} from 'lucide-angular';
import { ApiService } from '../../../core/api/api.service';
import { MotionService } from '../../../core/services/motion.service';
import { CountUpDirective } from '../../../shared/directives/count-up.directive';
import { type SavedAssistantProfile } from '../../assistant/assistant-page/assistant-page.component';

const PROFILE_STORAGE_KEY = 'meezan_assistant_profile';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink, LucideAngularModule, CountUpDirective],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
})
export class HomeComponent implements OnInit, AfterViewInit {
  readonly ArrowLeftIcon = ArrowLeft;
  readonly ChevronLeftIcon = ChevronLeft;
  readonly CompassIcon = Compass;
  readonly CalculatorIcon = Calculator;
  readonly BuildingIcon = Building2;
  readonly PieChartIcon = PieChart;
  readonly TrendingUpIcon = TrendingUp;
  readonly ShieldCheckIcon = ShieldCheck;
  readonly SparklesIcon = Sparkles;
  readonly ScaleIcon = Scale;
  readonly FlameIcon = Flame;

  totalStocksCount = 0;
  totalFundsCount = 0;
  indicesCount = 8;
  savedProfile: SavedAssistantProfile | null = null;

  constructor(
    private api: ApiService,
    private motion: MotionService,
    private host: ElementRef<HTMLElement>
  ) {}

  ngOnInit(): void {
    this.loadSavedProfile();
    this.loadData();
  }

  ngAfterViewInit(): void {
    const el = this.host.nativeElement;
    this.motion.animateHeroEntrance(el);
    this.motion.animateNumberLineBars(el);
    this.motion.animateStaggerCards(el, '.mz-stagger-item');
  }

  private loadSavedProfile(): void {
    try {
      const raw = localStorage.getItem(PROFILE_STORAGE_KEY);
      if (raw) {
        this.savedProfile = JSON.parse(raw) as SavedAssistantProfile;
      }
    } catch {
      this.savedProfile = null;
    }
  }

  loadData(): void {
    this.api.getStocks({ page: 1, pageSize: 1 }).subscribe({
      next: (res) => {
        this.totalStocksCount = res.totalCount || 0;
      },
      error: () => {}
    });

    this.api.getIndices().subscribe({
      next: (indices) => {
        if (indices?.length) {
          this.indicesCount = indices.length;
        }
      },
      error: () => {}
    });

    this.api.getFundStats().subscribe({
      next: (stats) => {
        if (stats?.totalCount) {
          this.totalFundsCount = stats.totalCount;
        }
      },
      error: () => {}
    });
  }
}
