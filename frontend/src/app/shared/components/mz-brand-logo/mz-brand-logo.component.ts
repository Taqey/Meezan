import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-mz-brand-logo',
  standalone: true,
  imports: [CommonModule],
  template: `
    <span class="mz-brand-lockup" [class.compact]="compact" [class.on-dark]="onDark">
      <span class="mz-brand-frame">
        <img src="brand/meezan-logo.jpg" alt="شعار ميزان" width="40" height="40" />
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
    .mz-brand-frame {
      width: 40px;
      height: 40px;
      border-radius: 11px;
      overflow: hidden;
      border: 1px solid var(--border-strong);
      background: #0c1b2a;
      flex-shrink: 0;
      box-shadow: 0 4px 12px rgba(12, 27, 42, 0.14);
    }
    .mz-brand-frame img {
      width: 100%;
      height: 100%;
      object-fit: cover;
      transform: scale(1.08);
      display: block;
    }
    .mz-brand-text {
      display: flex;
      flex-direction: column;
      line-height: 1.1;
    }
    .mz-brand-text strong {
      font-family: 'Readex Pro', 'IBM Plex Sans Arabic', sans-serif;
      font-size: 19px;
      font-weight: 700;
      letter-spacing: -0.02em;
      color: var(--ink);
    }
    .mz-brand-text small {
      font-size: 10.5px;
      font-weight: 600;
      color: var(--gold);
      margin-top: 2px;
      white-space: nowrap;
    }
    .on-dark .mz-brand-text strong {
      color: #f2f5f7;
    }
    .on-dark .mz-brand-text small {
      color: #e6b85c;
    }
  `]
})
export class MzBrandLogoComponent {
  @Input() compact = false;
  @Input() onDark = false;
}
