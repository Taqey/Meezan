import { AfterViewInit, Component, ElementRef, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavigationEnd, NavigationStart, Router, RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { Subscription } from 'rxjs';
import { FavoritesService } from '../../services/favorites.service';
import { SessionCacheService } from '../../services/session-cache.service';
import { ThemeService } from '../../services/theme.service';
import { MotionService } from '../../services/motion.service';
import { ToastHostComponent } from '../../../shared/components/toast-host/toast-host.component';
import { MzBrandLogoComponent } from '../../../shared/components/mz-brand-logo/mz-brand-logo.component';
import { MzThemeToggleComponent } from '../../../shared/components/mz-theme-toggle/mz-theme-toggle.component';
import {
  LucideAngularModule,
  Menu,
  X,
  ChevronDown,
  ArrowLeft
} from 'lucide-angular';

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
  readonly ChevronDownIcon = ChevronDown;
  readonly ArrowLeftIcon = ArrowLeft;

  isMenuOpen = false;
  isDrawerOpen = false;
  isMoreOpen = false;

  @ViewChild('mainContent') mainContent?: ElementRef<HTMLElement>;

  readonly headerHeight = 70;

  private routerSub: Subscription | null = null;
  private resizeHandler: (() => void) | null = null;
  private scrollResetTimer: ReturnType<typeof setTimeout> | null = null;
  private lastNavTrigger: string | null = null;
  private lastNavPathname: string | null = typeof window !== 'undefined' ? (window.location.hash ? window.location.hash.slice(1).split('?')[0] : window.location.pathname) : null;

  constructor(
    readonly favorites: FavoritesService,
    readonly themeService: ThemeService,
    private readonly motion: MotionService,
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
    this.motion.animatePageEnter(this.mainContent?.nativeElement ?? null);
    this.routerSub = this.router.events.subscribe((e) => {
      if (e instanceof NavigationStart) {
        this.lastNavTrigger = e.navigationTrigger ?? null;
        this.onNavigationStart(e.navigationTrigger ?? '', e.url);
      }
      if (e instanceof NavigationEnd) {
        this.isMoreOpen = false;
        const newPathname = e.urlAfterRedirects.split('?')[0].split('#')[0];
        const pathnameChanged = newPathname !== this.lastNavPathname;
        const previousPathname = this.lastNavPathname;
        this.lastNavPathname = newPathname;

        if (pathnameChanged) {
          if (this.scrollResetTimer !== null) clearTimeout(this.scrollResetTimer);
          this.performScrollReset(previousPathname, newPathname);
          requestAnimationFrame(() => {
            this.motion.animatePageEnter(this.mainContent?.nativeElement ?? null);
          });
        }
      }
    });
    this.resizeHandler = () => {
      if (window.innerWidth > 1040 && this.isDrawerOpen) {
        this.closeDrawer();
      }
    };
    window.addEventListener('resize', this.resizeHandler);
  }

  ngOnDestroy(): void {
    this.routerSub?.unsubscribe();
    this.routerSub = null;
    if (this.resizeHandler) {
      window.removeEventListener('resize', this.resizeHandler);
      this.resizeHandler = null;
    }
    if (this.scrollResetTimer !== null) {
      clearTimeout(this.scrollResetTimer);
      this.scrollResetTimer = null;
    }
  }

  toggleMore(): void {
    this.isMoreOpen = !this.isMoreOpen;
  }

  closeMore(): void {
    this.isMoreOpen = false;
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
}
