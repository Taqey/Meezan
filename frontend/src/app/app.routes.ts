import { Routes } from '@angular/router';
import { V2ShellComponent } from './v2/core/v2-shell.component';
import { LandingComponent } from './v2/pages/landing/landing.component';
import { MarketsTerminalComponent } from './v2/pages/markets/markets-terminal.component';
import { InvestorToolsComponent } from './v2/pages/tools/investor-tools.component';
import { AssistantPageComponent } from './features/assistant/assistant-page/assistant-page.component';
import { StockDetailComponent } from './features/stocks/stock-detail/stock-detail.component';
import { IndexDetailComponent } from './features/indices/index-detail/index-detail.component';
import { SectorsListComponent } from './features/sectors/sectors-list/sectors-list.component';
import { SectorDetailComponent } from './features/sectors/sector-detail/sector-detail.component';
import { FundDetailComponent } from './features/funds/fund-detail/fund-detail.component';
import { FundManagerDetailComponent } from './features/funds/fund-manager-detail/fund-manager-detail.component';
import { AdminLoginComponent } from './features/admin/admin-login/admin-login.component';
import { adminAuthGuard } from './core/auth/admin-auth.guard';

export const routes: Routes = [
  {
    path: '',
    component: V2ShellComponent,
    children: [
      { path: '', component: LandingComponent, pathMatch: 'full' },
      { path: 'assistant', component: AssistantPageComponent },
      { path: 'decisions', redirectTo: 'assistant', pathMatch: 'full' },

      // Unified FinTech Markets Terminal (zero old listing/card components)
      { path: 'markets', component: MarketsTerminalComponent, data: { tab: 'funds' } },
      { path: 'funds', component: MarketsTerminalComponent, data: { tab: 'funds' } },
      { path: 'stocks', component: MarketsTerminalComponent, data: { tab: 'stocks' } },
      { path: 'indices', component: MarketsTerminalComponent, data: { tab: 'indices' } },

      // Unified Investor Tools & Shariah Workspace
      { path: 'tools', component: InvestorToolsComponent, data: { tab: 'purification' } },
      { path: 'purification', component: InvestorToolsComponent, data: { tab: 'purification' } },
      { path: 'shariah-standards', component: InvestorToolsComponent, data: { tab: 'shariah' } },
      { path: 'favorites', component: InvestorToolsComponent, data: { tab: 'favorites' } },
      { path: 'portfolio', component: InvestorToolsComponent, data: { tab: 'favorites' } },
      { path: 'portfolio-simplifier', redirectTo: 'assistant', pathMatch: 'full' },

      // Detail Views
      { path: 'stocks/:code', component: StockDetailComponent },
      { path: 'funds/:slug', component: FundDetailComponent },
      { path: 'fund-managers/:id', component: FundManagerDetailComponent },
      { path: 'indices/Sectoral-Indices', component: SectorsListComponent },
      { path: 'indices/Sectoral-Indices/:id', component: SectorDetailComponent },
      { path: 'indices/:code', component: IndexDetailComponent },
      { path: 'sectors', redirectTo: 'indices/Sectoral-Indices', pathMatch: 'full' },
      { path: 'sectors/:id', redirectTo: 'indices/Sectoral-Indices/:id' }
    ]
  },
  { path: 'admin/login', component: AdminLoginComponent },
  {
    path: 'admin',
    canActivate: [adminAuthGuard],
    loadChildren: () => import('./features/admin/admin.routes').then((m) => m.adminRoutes)
  },
  { path: 'portal/login', redirectTo: 'admin/login' },
  { path: 'portal/dashboard', redirectTo: 'admin/market-data' },
  { path: '**', redirectTo: '' }
];
