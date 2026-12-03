import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-mz-brand-logo',
  standalone: true,
  imports: [CommonModule],
  template: `
    <span class="mz-brand-lockup" [class.compact]="compact">
      <span class="mz-brand-emblem" aria-hidden="true">
        <svg viewBox="0 0 36 36" fill="none" xmlns="http://www.w3.org/2000/svg">
          <rect width="36" height="36" rx="10" fill="#0F172A" />
          <path d="M18 8V27" stroke="#10B981" stroke-width="2.2" stroke-linecap="round" />
          <path d="M10 13.5L18 11L26 13.5" stroke="#F8FAFC" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" />
          <path d="M8.5 21.5C8.5 23.1569 9.84315 24.5 11.5 24.5C13.1569 24.5 14.5 23.1569 14.5 21.5L11.5 15L8.5 21.5Z" fill="#10B981" fill-opacity="0.22" stroke="#10B981" stroke-width="1.6" stroke-linejoin="round" />
          <path d="M21.5 20C21.5 21.6569 22.8431 23 24.5 23C26.1569 23 27.5 21.6569 27.5 20L24.5 13.5L21.5 20Z" fill="#10B981" fill-opacity="0.22" stroke="#10B981" stroke-width="1.6" stroke-linejoin="round" />
          <path d="M13.5 27.5H22.5" stroke="#F8FAFC" stroke-width="2" stroke-linecap="round" />
        </svg>
      </span>
      <span class="mz-brand-text">
        <strong>ميزان</strong>
        <small *ngIf="!compact">المساعد الاقتصادي</small>
      </span>
    </span>
  `,
  styles: [`
    .mz-brand-lockup {
      display: inline-flex;
      align-items: center;
      gap: 10px;
      direction: rtl;
    }
    .mz-brand-emblem {
      width: 36px;
      height: 36px;
      border-radius: 10px;
      overflow: hidden;
      flex-shrink: 0;
      display: inline-flex;
      box-shadow: 0 2px 8px rgba(15, 23, 42, 0.16);
      border: 1px solid rgba(16, 185, 129, 0.35);
    }
    .mz-brand-emblem svg {
      width: 100%;
      height: 100%;
      display: block;
    }
    .mz-brand-text {
      display: flex;
      flex-direction: column;
      line-height: 1.1;
    }
    .mz-brand-text strong {
      font-size: 18px;
      font-weight: 800;
      letter-spacing: -0.02em;
      color: var(--ink);
    }
    .mz-brand-text small {
      font-size: 11.5px;
      font-weight: 600;
      color: var(--accent);
      margin-top: 2px;
      white-space: nowrap;
    }
  `]
})
export class MzBrandLogoComponent {
  @Input() compact = false;
}
