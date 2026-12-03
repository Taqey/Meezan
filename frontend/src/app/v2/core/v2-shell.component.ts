import { AfterViewInit, Component, ElementRef, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Subscription, filter } from 'rxjs';
import { LucideAngularModule, ArrowLeft, Menu, X } from 'lucide-angular';
import { MzBrandLogoComponent } from '../../shared/components/mz-brand-logo/mz-brand-logo.component';
import { MzThemeToggleComponent } from '../../shared/components/mz-theme-toggle/mz-theme-toggle.component';
import { ToastHostComponent } from '../../shared/components/toast-host/toast-host.component';
import { FavoritesService } from '../../core/services/favorites.service';
import { MotionEngineService } from './motion-engine.service';

@Component({
  selector: 'app-v2-shell',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    LucideAngularModule,
    MzBrandLogoComponent,
    MzThemeToggleComponent,
    ToastHostComponent
  ],
  templateUrl: './v2-shell.component.html',
  styleUrl: './v2-shell.component.css'
})
export class V2ShellComponent implements AfterViewInit, OnDestroy {
  readonly ArrowLeftIcon = ArrowLeft;
  readonly MenuIcon = Menu;
  readonly XIcon = X;

  @ViewChild('v2Main') v2Main?: ElementRef<HTMLElement>;

  drawerOpen = false;
  private sub?: Subscription;
  private lastPath = '';

  constructor(
    private readonly router: Router,
    private readonly motion: MotionEngineService,
    readonly favorites: FavoritesService
  ) {}

  get favCount(): number {
    return this.favorites.count();
  }

  ngAfterViewInit(): void {
    this.lastPath = this.router.url.split('?')[0];
    this.motion.pageEnter(this.v2Main?.nativeElement ?? null);

    this.sub = this.router.events
      .pipe(filter((e): e is NavigationEnd => e instanceof NavigationEnd))
      .subscribe((e) => {
        const nextPath = e.urlAfterRedirects.split('?')[0];
        this.drawerOpen = false;
        if (nextPath !== this.lastPath) {
          this.lastPath = nextPath;
          window.scrollTo({ top: 0, behavior: 'auto' });
          requestAnimationFrame(() => {
            this.motion.pageEnter(this.v2Main?.nativeElement ?? null);
          });
        }
      });
  }

  toggleDrawer(): void {
    this.drawerOpen = !this.drawerOpen;
  }

  closeDrawer(): void {
    this.drawerOpen = false;
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }
}
