import { Component, ElementRef, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  Search,
  ChevronLeft,
  ChevronRight,
  Heart,
  ShieldCheck,
  PieChart,
  TrendingUp,
  BarChart3
} from 'lucide-angular';
import {
  MeezanGatewayService,
  type OverviewIndexItem,
  type TerminalFundRow,
  type TerminalStockRow
} from '../../core/meezan-gateway.service';
import { MotionEngineService } from '../../core/motion-engine.service';
import { FavoritesService } from '../../../core/services/favorites.service';

export type MarketTab = 'funds' | 'stocks' | 'indices';

@Component({
  selector: 'app-markets-terminal',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, LucideAngularModule],
  templateUrl: './markets-terminal.component.html',
  styleUrl: './markets-terminal.component.css'
})
export class MarketsTerminalComponent implements OnInit {
  readonly SearchIcon = Search;
  readonly ChevronLeftIcon = ChevronLeft;
  readonly ChevronRightIcon = ChevronRight;
  readonly HeartIcon = Heart;
  readonly ShieldIcon = ShieldCheck;
  readonly FundsIcon = PieChart;
  readonly StocksIcon = TrendingUp;
  readonly IndicesIcon = BarChart3;

  tab: MarketTab = 'funds';
  search = '';
  shariahOnly = false;
  sortBy = 'return1Y';
  page = 1;
  readonly pageSize = 20;

  loading = false;
  totalCount = 0;

  funds: TerminalFundRow[] = [];
  stocks: TerminalStockRow[] = [];
  indices: OverviewIndexItem[] = [];

  summary = {
    totalFunds: 172,
    shariahFunds: 31,
    totalStocks: 261,
    totalIndices: 8
  };

  constructor(
    private readonly route: ActivatedRoute,
    private readonly gateway: MeezanGatewayService,
    private readonly motion: MotionEngineService,
    private readonly favorites: FavoritesService,
    private readonly host: ElementRef<HTMLElement>
  ) {}

  ngOnInit(): void {
    const initial = this.route.snapshot.data['tab'] as MarketTab | undefined;
    if (initial === 'funds' || initial === 'stocks' || initial === 'indices') {
      this.tab = initial;
    }

    this.gateway.getOverview().subscribe({
      next: (o) => {
        this.summary = {
          totalFunds: o.totalFunds,
          shariahFunds: o.shariahFunds,
          totalStocks: o.totalStocks,
          totalIndices: o.totalIndices
        };
      },
      error: () => {}
    });

    this.loadTab();
  }

  switchTab(t: MarketTab): void {
    if (this.tab === t) return;
    this.tab = t;
    this.page = 1;
    this.search = '';
    this.shariahOnly = false;
    this.sortBy = t === 'funds' ? 'return1Y' : 'changePct';
    this.loadTab();
  }

  applyFilter(): void {
    this.page = 1;
    this.loadTab();
  }

  setPage(p: number): void {
    if (p < 1 || p > this.totalPages || p === this.page) return;
    this.page = p;
    this.loadTab();
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount / this.pageSize));
  }

  isFav(symbol: string): boolean {
    return this.favorites.isFavorite(symbol);
  }

  toggleFav(symbol: string, e: Event): void {
    e.preventDefault();
    e.stopPropagation();
    this.favorites.toggle(symbol);
  }

  shariahLabel(status: string): string {
    const s = status.toLowerCase();
    if (s === 'compliant') return 'متوافق';
    if (s === 'noncompliant' || s === 'non_compliant') return 'غير متوافق';
    return 'قيد المراجعة';
  }

  shariahClass(status: string): string {
    const s = status.toLowerCase();
    if (s === 'compliant') return 'good';
    if (s === 'noncompliant' || s === 'non_compliant') return 'bad';
    return 'neutral';
  }

  loadTab(): void {
    this.loading = true;

    if (this.tab === 'funds') {
      this.gateway.getFunds({
        search: this.search,
        isIslamic: this.shariahOnly ? true : null,
        sortBy: this.sortBy,
        sortDir: 'desc',
        page: this.page,
        pageSize: this.pageSize
      }).subscribe({
        next: (res) => {
          this.funds = res.items;
          this.totalCount = res.totalCount;
          this.loading = false;
          requestAnimationFrame(() => this.motion.staggerRows(this.host.nativeElement));
        },
        error: () => { this.loading = false; }
      });
      return;
    }

    if (this.tab === 'stocks') {
      this.gateway.getStocks({
        search: this.search,
        shariahStatus: this.shariahOnly ? 'Compliant' : null,
        sortBy: this.sortBy,
        sortDir: 'desc',
        page: this.page,
        pageSize: this.pageSize
      }).subscribe({
        next: (res) => {
          this.stocks = res.items;
          this.totalCount = res.totalCount;
          this.loading = false;
          requestAnimationFrame(() => this.motion.staggerRows(this.host.nativeElement));
        },
        error: () => { this.loading = false; }
      });
      return;
    }

    this.gateway.getIndices().subscribe({
      next: (list) => {
        const q = this.search.trim().toLowerCase();
        this.indices = q
          ? list.filter((i) => i.code.toLowerCase().includes(q) || i.nameAr.toLowerCase().includes(q))
          : list;
        this.totalCount = this.indices.length;
        this.loading = false;
        requestAnimationFrame(() => this.motion.staggerRows(this.host.nativeElement));
      },
      error: () => { this.loading = false; }
    });
  }
}
