import { AfterViewInit, Component, ElementRef, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavigationEnd, NavigationStart, Router, RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { Subscription } from 'rxjs';
import { FavoritesService } from '../../services/favorites.service';
import { SessionCacheService } from '../../services/session-cache.service';
import { ThemeService } from '../../services/theme.service';
import { ToastHostComponent } from '../../../shared/components/toast-host/toast-host.component';
import { MzBrandLogoComponent } from '../../../shared/components/mz-brand-logo/mz-brand-logo.component';
import { MzThemeToggleComponent } from '../../../shared/components/mz-theme-toggle/mz-theme-toggle.component';
import {
  LucideAngularModule,
  Menu,
  X
} from 'lucide-angular';

/**
 * Public site shell: header + drawer + footer + navigation.
 * Wraps all public pages (home, decisions, stocks, funds, indices, portfolio, shariah).
 */
@Component({
  selector: 'app-public-layout',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    LucideAngularModule,
    ToastHostComponent,
    MzBrandLogoComponent,
    MzThemeToggleComponent
  ],
  templateUrl: './public-layout.component.html',
  styleUrl: './public-layout.component.css',
})
export class PublicLayoutComponent implements AfterViewInit, OnDestroy {
  readonly MenuIcon = Menu;
  readonly XIcon = X;

  isMenuOpen = false;
  isDrawerOpen = false;

  readonly headerHeight = 68;

  private routerSub: Subscription | null = null;
  private resizeHandler: (() => void) | null = null;
  private remeasureTimer: ReturnType<typeof setTimeout> | null = null;
  private scrollResetTimer: ReturnType<typeof setTimeout> | null = null;
  private lastNavTrigger: string | null = null;
  private lastNavPathname: string | null = typeof window !== 'undefined' ? (window.location.hash ? window.location.hash.slice(1).split('?')[0] : window.location.pathname) : null;

  constructor(
    readonly favorites: FavoritesService,
    readonly themeService: ThemeService,
    private readonly cache: SessionCacheService,
    private readonly router: Router,
    private readonly host: ElementRef<HTMLElement>
  ) {}

  get favCount(): number {
    return this.favorites.count();
  }

  ngAfterViewInit(): void {
    if (typeof history !== 'undefined' && 'scrollRestoration' in history) {
      history.scrollRestoration = 'manual';
    }
    this.routerSub = this.router.events.subscribe((e) => {
      if (e instanceof NavigationStart) {
        this.lastNavTrigger = e.navigationTrigger ?? null;
        this.onNavigationStart(e.navigationTrigger ?? '', e.url);
      }
      if (e instanceof NavigationEnd) {
        const newPathname = e.urlAfterRedirects.split('?')[0].split('#')[0];
        const pathnameChanged = newPathname !== this.lastNavPathname;
        const previousPathname = this.lastNavPathname;
        this.lastNavPathname = newPathname;

        if (pathnameChanged) {
          if (this.scrollResetTimer !== null) clearTimeout(this.scrollResetTimer);
          this.performScrollReset(previousPathname, newPathname);
        }
        this.scheduleIndicatorUpdate();
      }
    });
    this.resizeHandler = () => {
      if (window.innerWidth > 1100 && this.isDrawerOpen) {
        this.closeDrawer();
      }
      this.scheduleIndicatorUpdate();
    };
    window.addEventListener('resize', this.resizeHandler);
    this.scheduleIndicatorUpdate();
    if (typeof document !== 'undefined' && document.fonts) {
      document.fonts.ready.then(() => this.scheduleIndicatorUpdate()).catch(() => {});
    }
  }

  ngOnDestroy(): void {
    this.routerSub?.unsubscribe();
    this.routerSub = null;
    if (this.resizeHandler) {
      window.removeEventListener('resize', this.resizeHandler);
      this.resizeHandler = null;
    }
    if (this.remeasureTimer !== null) {
      clearTimeout(this.remeasureTimer);
      this.remeasureTimer = null;
    }
    if (this.scrollResetTimer !== null) {
      clearTimeout(this.scrollResetTimer);
      this.scrollResetTimer = null;
    }
  }

  toggleMenu(): void {
    this.toggleDrawer();
  }

  closeMenu(): void {
    this.closeDrawer();
  }

  toggleDrawer(): void {
    this.isDrawerOpen = !this.isDrawerOpen;
    this.isMenuOpen = this.isDrawerOpen;
  }

  closeDrawer(): void {
    this.isDrawerOpen = false;
    this.isMenuOpen = false;
  }

  private readonly listRouteKeys: Record<string, string> = {
    '/stocks': 'stocks-list',
    '/funds': 'funds-list',
    '/indices': 'indices-list',
    '/indices/Sectoral-Indices': 'sectors-list',
    '/sectors': 'sectors-list'
  };

  private isBackNavFromOwnDetail(prevPath: string | null, nextPath: string): boolean {
    if (!prevPath) return false;
    const p = prevPath.replace(/\/+$/, '');
    const n = nextPath.replace(/\/+$/, '');
    if (n === '/stocks' && p.startsWith('/stocks/')) return true;
    if (n === '/funds' && (p.startsWith('/funds/') || p.startsWith('/fund-managers/'))) return true;
    if (n === '/indices' && p.startsWith('/indices/') && !p.startsWith('/indices/Sectoral-Indices')) return true;
    if ((n === '/indices/Sectoral-Indices' || n === '/sectors') && (p.startsWith('/indices/Sectoral-Indices/') || p.startsWith('/sectors/'))) return true;
    return false;
  }

  private onNavigationStart(trigger: string, destUrl: string): void {
    if (trigger === 'popstate') return;
    const destPathname = destUrl.split('?')[0].split('#')[0];
    const leavingPath = this.lastNavPathname;
    if (!leavingPath) return;
    const leavingKey = this.listRouteKeys[leavingPath.replace(/\/+$/, '')];
    if (!leavingKey) return;
    if (destPathname === leavingPath) return;

    const goingIntoOwnChild = this.isGoingIntoOwnDetail(leavingPath, destPathname);
    if (!goingIntoOwnChild) {
      this.cache.preventSaveOnce(leavingKey);
    }
  }

  private isGoingIntoOwnDetail(leavingPath: string, destPath: string): boolean {
    const l = leavingPath.replace(/\/+$/, '');
    const d = destPath.replace(/\/+$/, '');
    if (l === '/stocks' && d.startsWith('/stocks/')) return true;
    if (l === '/funds' && (d.startsWith('/funds/') || d.startsWith('/fund-managers/'))) return true;
    if (l === '/indices' && d.startsWith('/indices/') && !d.startsWith('/indices/Sectoral-Indices')) return true;
    if ((l === '/indices/Sectoral-Indices' || l === '/sectors') && (d.startsWith('/indices/Sectoral-Indices/') || d.startsWith('/sectors/'))) return true;
    return false;
  }

  private performScrollReset(prevPath: string | null, nextPath: string): void {
    const listKey = this.listRouteKeys[nextPath.replace(/\/+$/, '')];
    const isBackFromChild = this.isBackNavFromOwnDetail(prevPath, nextPath);
    const isPopstate = this.lastNavTrigger === 'popstate';

    if (listKey && isBackFromChild) {
      this.cache.allowRestoreOnce(listKey);
    } else if (listKey && !isBackFromChild && !isPopstate) {
      this.cache.clearScroll(listKey);
    }

    if (!isBackFromChild && !isPopstate) {
      const resetScroll = () => {
        window.scrollTo({ left: 0, top: 0, behavior: 'instant' as ScrollBehavior });
        document.documentElement.scrollTop = 0;
        document.body.scrollTop = 0;
      };
      resetScroll();
      requestAnimationFrame(() => {
        resetScroll();
        requestAnimationFrame(resetScroll);
      });
    }
  }

  private scheduleIndicatorUpdate(): void {
    if (this.remeasureTimer !== null) clearTimeout(this.remeasureTimer);
    this.remeasureTimer = setTimeout(() => this.updateIndicator(), 0);
  }

  private updateIndicator(): void {
    const root = this.host.nativeElement;
    const bar = root.querySelector<HTMLElement>('.nav-indicator');
    const nav = root.querySelector<HTMLElement>('.nav-links');
    const active = root.querySelector<HTMLElement>('.nav-links a.active');
    if (!bar || !nav || !active) {
      bar?.classList.remove('on');
      return;
    }
    const navRect = nav.getBoundingClientRect();
    const linkRect = active.getBoundingClientRect();
    if (linkRect.width <= 0) {
      bar.classList.remove('on');
      return;
    }
    const x = linkRect.left - navRect.left;
    const y = linkRect.bottom - navRect.top - 2;
    bar.style.transform = `translate(${x}px, ${y}px)`;
    bar.style.width = `${linkRect.width}px`;
    bar.classList.add('on');
  }
}
