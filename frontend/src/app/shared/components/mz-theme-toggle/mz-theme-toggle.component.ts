import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LucideAngularModule, Sun, Moon } from 'lucide-angular';
import { ThemeService } from '../../../core/services/theme.service';

@Component({
  selector: 'app-mz-theme-toggle',
  standalone: true,
  imports: [CommonModule, LucideAngularModule],
  template: `
    <button
      type="button"
      class="theme-toggle-btn"
      (click)="themeService.toggle()"
      [attr.aria-label]="themeService.theme() === 'dark' ? 'تبديل للوضع الفاتح' : 'تبديل للوضع الداكن'"
      [attr.title]="themeService.theme() === 'dark' ? 'الوضع الفاتح' : 'الوضع الداكن'">
      <lucide-icon [img]="themeService.theme() === 'dark' ? SunIcon : MoonIcon" size="18"></lucide-icon>
      <span class="theme-toggle-label" *ngIf="showLabel">
        {{ themeService.theme() === 'dark' ? 'الوضع الفاتح' : 'الوضع الداكن' }}
      </span>
    </button>
  `,
  styles: [`
    .theme-toggle-btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: 8px;
      min-width: 40px;
      height: 40px;
      padding: 0 10px;
      border-radius: 10px;
      border: 1px solid var(--border);
      background: var(--card);
      color: var(--foreground);
      cursor: pointer;
      transition: background-color 140ms ease, border-color 140ms ease, color 140ms ease;
    }
    .theme-toggle-btn:hover {
      background: var(--surface-tint);
      border-color: var(--border-strong);
      color: var(--primary);
    }
    .theme-toggle-label {
      font-size: 13px;
      font-weight: 600;
    }
  `]
})
export class MzThemeToggleComponent {
  readonly themeService = inject(ThemeService);
  readonly SunIcon = Sun;
  readonly MoonIcon = Moon;
  showLabel = false;
}
