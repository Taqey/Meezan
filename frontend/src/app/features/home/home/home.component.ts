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
  Sparkles
} from 'lucide-angular';
import { ApiService } from '../../../core/api/api.service';
import { MotionService } from '../../../core/services/motion.service';
import { HeroCanvasComponent } from '../../../shared/components/hero-canvas/hero-canvas.component';
import { MzListingCardComponent } from '../../../shared/components/ui/mz-listing-card/mz-listing-card.component';
import { type MzListingCardData } from '../../../shared/components/ui/models/mz-listing-card-data.model';
import { stockToCard } from '../../../shared/components/ui/mappers/stock-to-card.util';
import { CountUpDirective } from '../../../shared/directives/count-up.directive';
import { RevealDirective } from '../../../shared/directives/reveal.directive';
import { StockListItemDto } from '../../../shared/models/api.models';
import { type SavedAssistantProfile } from '../../assistant/assistant-page/assistant-page.component';

const PROFILE_STORAGE_KEY = 'meezan_assistant_profile';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink, LucideAngularModule, HeroCanvasComponent, MzListingCardComponent, CountUpDirective, RevealDirective],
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

  totalStocksCount = 0;
  totalFundsCount = 0;
  indicesCount = 8;
  topStocks: StockListItemDto[] = [];
  topCards: MzListingCardData[] = [];
  readonly skeletonSlots = [0, 1, 2, 3, 4, 5];
  trackCard = (_: number, c: MzListingCardData) => c.id;
  loading = true;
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
    this.motion.animateStaggerCards(el, '.value-card');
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
    this.loading = true;
    this.api.getStocks({ page: 1, pageSize: 6, sortBy: 'changePct', sortDir: 'desc' }).subscribe({
      next: (res) => {
        this.topStocks = (res.items || []).slice(0, 6);
        this.topCards = this.topStocks.map((s) => stockToCard(s));
        this.totalStocksCount = res.totalCount || 0;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });

    this.api.getIndices().subscribe({
      next: (indices) => {
        if (indices?.length) {
          this.indicesCount = indices.length;
        }
      }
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
