import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-mz-brand-logo',
  standalone: true,
  imports: [CommonModule],
  template: `
    <span class="mz-brand-lockup" [class.compact]="compact">
      <span class="mz-brand-frame">
        <img src="brand/meezan-logo.jpg" alt="ميزان" width="36" height="36" />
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
      width: 36px;
      height: 36px;
      border-radius: 10px;
      overflow: hidden;
      border: 1px solid var(--border);
      background: #0c1b2a;
      flex-shrink: 0;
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
      font-size: 18px;
      font-weight: 700;
      color: var(--ink);
    }
    .mz-brand-text small {
      font-size: 10.5px;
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
