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
          <rect x="2" y="2" width="32" height="32" rx="10" class="emblem-bg" />
          <path d="M18 8V27" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" />
          <path d="M9.5 13.5H26.5" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" />
          <path d="M9.5 13.5L6.8 20.5H12.2L9.5 13.5Z" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round" />
          <path d="M26.5 13.5L23.8 20.5H29.2L26.5 13.5Z" stroke="currentColor" stroke-width="1.6" stroke-linejoin="round" />
          <path d="M13.5 27H22.5" stroke="currentColor" stroke-width="2.1" stroke-linecap="round" />
          <circle cx="18" cy="13.5" r="2.2" class="emblem-gold" />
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
      color: var(--ink);
    }
    .mz-brand-emblem {
      width: 38px;
      height: 38px;
      display: grid;
      place-items: center;
      color: #ffffff;
      flex-shrink: 0;
    }
    .mz-brand-emblem svg {
      width: 38px;
      height: 38px;
      display: block;
    }
    .emblem-bg {
      fill: var(--primary);
    }
    .emblem-gold {
      fill: var(--gold, #e5b552);
    }
    :host-context([data-theme="dark"]) .mz-brand-emblem {
      color: #062118;
    }
    .mz-brand-text {
      display: flex;
      flex-direction: column;
      line-height: 1.1;
    }
    .mz-brand-text strong {
      font-size: 19px;
      font-weight: 900;
      letter-spacing: -0.02em;
      color: var(--ink);
    }
    .mz-brand-text small {
      font-size: 10px;
      font-weight: 700;
      color: var(--primary);
      margin-top: 2px;
      white-space: nowrap;
    }
  `]
})
export class MzBrandLogoComponent {
  @Input() compact = false;
}
