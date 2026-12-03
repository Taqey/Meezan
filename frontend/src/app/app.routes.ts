import { Routes } from '@angular/router';
import { PublicLayoutComponent } from './core/layouts/public-layout/public-layout.component';
import { HomeComponent } from './features/home/home/home.component';
import { AssistantPageComponent } from './features/assistant/assistant-page/assistant-page.component';
import { DecisionsHubComponent } from './features/decisions/decisions-hub/decisions-hub.component';
import { StocksListComponent } from './features/stocks/stocks-list/stocks-list.component';
import { StockDetailComponent } from './features/stocks/stock-detail/stock-detail.component';
import { IndicesListComponent } from './features/indices/indices-list/indices-list.component';
import { IndexDetailComponent } from './features/indices/index-detail/index-detail.component';
import { SectorsListComponent } from './features/sectors/sectors-list/sectors-list.component';
import { SectorDetailComponent } from './features/sectors/sector-detail/sector-detail.component';
import { FundsListComponent } from './features/funds/funds-list/funds-list.component';
import { FundDetailComponent } from './features/funds/fund-detail/fund-detail.component';
import { FundManagerDetailComponent } from './features/funds/fund-manager-detail/fund-manager-detail.component';
import { AdminLoginComponent } from './features/admin/admin-login/admin-login.component';
import { ShariahStandardsComponent } from './features/sharia/shariah-standards/shariah-standards.component';
import { PurificationComponent } from './features/sharia/purification/purification.component';
import { FavoritesComponent } from './features/favorites/favorites/favorites.component';
import { PortfolioComponent } from './features/portfolio/portfolio/portfolio.component';
import { PortfolioSimplifierComponent } from './features/portfolio/portfolio-simplifier/portfolio-simplifier.component';
import { adminAuthGuard } from './core/auth/admin-auth.guard';

export const routes: Routes = [
  // Public site shell (header + footer + navigation)
  {
    path: '',
    component: PublicLayoutComponent,
    children: [
      { path: '', component: HomeComponent, pathMatch: 'full' },
      { path: 'assistant', component: AssistantPageComponent },
      { path: 'decisions', redirectTo: 'assistant', pathMatch: 'full' },
      { path: 'stocks', component: StocksListComponent },
      { path: 'stocks/:code', component: StockDetailComponent },
      { path: 'funds', component: FundsListComponent },
      { path: 'funds/:slug', component: FundDetailComponent },
      { path: 'fund-managers/:id', component: FundManagerDetailComponent },
      { path: 'portfolio', component: PortfolioComponent },
      { path: 'portfolio-simplifier', component: PortfolioSimplifierComponent },
      { path: 'shariah-standards', component: ShariahStandardsComponent },
      { path: 'purification', component: PurificationComponent },
      { path: 'favorites', component: FavoritesComponent },
      { path: 'indices', component: IndicesListComponent },
      { path: 'indices/Sectoral-Indices', component: SectorsListComponent },
      { path: 'indices/Sectoral-Indices/:id', component: SectorDetailComponent },
      { path: 'indices/:code', component: IndexDetailComponent },
      { path: 'sectors', redirectTo: 'indices/Sectoral-Indices', pathMatch: 'full' },
      { path: 'sectors/:id', redirectTo: 'indices/Sectoral-Indices/:id' }
    ]
  },
  // Admin login: blank/minimal layout (no shell at all)
  { path: 'admin/login', component: AdminLoginComponent },
  // Admin portal: lazy-loaded dashboard shell (sidebar + top bar), guarded
  {
    path: 'admin',
    canActivate: [adminAuthGuard],
    loadChildren: () => import('./features/admin/admin.routes').then((m) => m.adminRoutes)
  },
  // Legacy admin URLs ('/admin' itself resolves inside the lazy tree,
  // whose empty child redirects to 'market-data')
  { path: 'portal/login', redirectTo: 'admin/login' },
  { path: 'portal/dashboard', redirectTo: 'admin/market-data' },
  { path: '**', redirectTo: '' }
];
