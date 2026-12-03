import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { LucideAngularModule, Calculator, ShieldCheck, Heart, Trash2, ChevronLeft } from 'lucide-angular';
import { FavoritesService } from '../../../core/services/favorites.service';

export type ToolsTab = 'purification' | 'shariah' | 'favorites';

@Component({
  selector: 'app-investor-tools',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, LucideAngularModule],
  templateUrl: './investor-tools.component.html',
  styleUrl: './investor-tools.component.css'
})
export class InvestorToolsComponent implements OnInit {
  readonly CalcIcon = Calculator;
  readonly ShieldIcon = ShieldCheck;
  readonly HeartIcon = Heart;
  readonly TrashIcon = Trash2;
  readonly ChevronLeftIcon = ChevronLeft;

  tab: ToolsTab = 'purification';

  // Purification calculator state
  sharesCount = 1000;
  dividendPerShare = 2.5;
  impureRatioPct = 2.4;

  constructor(
    private readonly route: ActivatedRoute,
    readonly favorites: FavoritesService
  ) {}

  ngOnInit(): void {
    const initial = this.route.snapshot.data['tab'] as ToolsTab | undefined;
    if (initial === 'purification' || initial === 'shariah' || initial === 'favorites') {
      this.tab = initial;
    }
  }

  get totalDividend(): number {
    return Math.max(0, Number(this.sharesCount || 0) * Number(this.dividendPerShare || 0));
  }

  get purificationAmount(): number {
    return Math.round(this.totalDividend * (Number(this.impureRatioPct || 0) / 100) * 100) / 100;
  }

  get netHalalDividend(): number {
    return Math.max(0, Math.round((this.totalDividend - this.purificationAmount) * 100) / 100);
  }

  get favoriteSymbols(): string[] {
    return this.favorites.favorites();
  }

  removeFavorite(symbol: string): void {
    this.favorites.toggle(symbol);
  }
}
