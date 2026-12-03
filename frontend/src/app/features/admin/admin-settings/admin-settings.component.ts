import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/api/api.service';

interface SettingRow {
  id: number;
  key: string;
  value: string;
  description?: string | null;
  updatedAt: string;
}

@Component({
  selector: 'app-admin-settings',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="settings-grid">
      <!-- Quick Assistant Economic Constants -->
      <section class="admin-card">
        <div class="card-head">
          <div>
            <h2>ثوابت المساعد الاقتصادي</h2>
            <p>تعديل المؤشرات المرجعية التي يعتمد عليها المساعد الاقتصادي وحاسبات القرار فورياً.</p>
          </div>
          <button type="button" class="btn btn-primary btn-sm" (click)="saveAssistantDefaults()" [disabled]="saving">
            {{ saving ? 'جارٍ الحفظ...' : 'حفظ ثوابت المساعد' }}
          </button>
        </div>

        <div class="fields-grid">
          <label class="field">
            <span>معدل التضخم المرجعي (%)</span>
            <input type="number" step="0.1" [(ngModel)]="assistantCfg['ASSISTANT_INFLATION_RATE']" />
          </label>
          <label class="field">
            <span>عائد الأذون المرجعي للدين (%)</span>
            <input type="number" step="0.5" [(ngModel)]="assistantCfg['ASSISTANT_DEBT_REF_RATE']" />
          </label>
          <label class="field">
            <span>هامش مقارنة الدين (%)</span>
            <input type="number" step="0.5" [(ngModel)]="assistantCfg['ASSISTANT_DEBT_MARGIN']" />
          </label>
          <label class="field">
            <span>حد الأقساط الآمن — أخضر (%)</span>
            <input type="number" step="1" [(ngModel)]="assistantCfg['ASSISTANT_DTI_GREEN']" />
          </label>
          <label class="field">
            <span>حد الأقساط — تحذير (%)</span>
            <input type="number" step="1" [(ngModel)]="assistantCfg['ASSISTANT_DTI_YELLOW']" />
          </label>
          <label class="field">
            <span>حد الأقساط — خطر (%)</span>
            <input type="number" step="1" [(ngModel)]="assistantCfg['ASSISTANT_DTI_ORANGE']" />
          </label>
          <label class="field">
            <span>العائد التوضيحي للدخل الثابت (%)</span>
            <input type="number" step="0.5" [(ngModel)]="assistantCfg['ASSISTANT_RET_FI']" />
          </label>
          <label class="field">
            <span>العائد التوضيحي للمؤشرات (%)</span>
            <input type="number" step="0.5" [(ngModel)]="assistantCfg['ASSISTANT_RET_INDEX']" />
          </label>
          <label class="field">
            <span>العائد التوضيحي للذهب (%)</span>
            <input type="number" step="0.5" [(ngModel)]="assistantCfg['ASSISTANT_RET_GOLD']" />
          </label>
        </div>
        <div class="notice ok" *ngIf="message">{{ message }}</div>
      </section>

      <!-- All System Settings Key-Value Manager -->
      <section class="admin-card">
        <div class="card-head">
          <div>
            <h2>كل إعدادات النظام (SystemSettings)</h2>
            <p>إضافة أو تعديل أو حذف أي إعداد مخزن في قاعدة البيانات.</p>
          </div>
        </div>

        <form class="add-row" (ngSubmit)="addOrUpdateCustom()">
          <input type="text" [(ngModel)]="newKey" name="newKey" placeholder="المفتاح (مثل USD_EGP_RATE)" required />
          <input type="text" [(ngModel)]="newValue" name="newValue" placeholder="القيمة" required />
          <input type="text" [(ngModel)]="newDesc" name="newDesc" placeholder="وصف مختصر (اختياري)" />
          <button type="submit" class="btn btn-primary btn-sm">حفظ الإعداد</button>
        </form>

        <div class="table-wrap" *ngIf="allSettings.length; else emptySettings">
          <table>
            <thead>
              <tr>
                <th>المفتاح</th>
                <th>القيمة</th>
                <th>الوصف</th>
                <th>إجراءات</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let s of allSettings">
                <td class="mono">{{ s.key }}</td>
                <td><input type="text" class="inline-val" [(ngModel)]="s.value" /></td>
                <td class="muted">{{ s.description || '—' }}</td>
                <td class="actions-cell">
                  <button type="button" class="btn btn-outline btn-sm" (click)="saveRow(s)">تحديث</button>
                  <button type="button" class="btn btn-outline btn-sm danger" (click)="deleteRow(s.key)">حذف</button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <ng-template #emptySettings>
          <p class="muted">لا توجد إعدادات مخصصة مسجلة بعد — يمكنك حفظ ثوابت المساعد أو إضافة إعداد جديد بالأعلى.</p>
        </ng-template>
      </section>
    </div>
  `,
  styles: [`
    .settings-grid { display: flex; flex-direction: column; gap: 20px; }
    .admin-card { background: var(--surface); border: 1px solid var(--border); border-radius: 16px; padding: 22px; }
    .card-head { display: flex; flex-wrap: wrap; justify-content: space-between; align-items: flex-start; gap: 12px; margin-bottom: 18px; }
    .card-head h2 { margin: 0 0 4px; font-size: 18px; color: var(--ink); }
    .card-head p { margin: 0; font-size: 13px; color: var(--ink-muted); }
    .fields-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(210px, 1fr)); gap: 14px; }
    .field { display: flex; flex-direction: column; gap: 6px; }
    .field span { font-size: 12px; font-weight: 600; color: var(--ink-secondary); }
    .field input, .add-row input, .inline-val {
      height: 38px; padding: 0 12px; border-radius: 10px; border: 1px solid var(--border);
      background: var(--bg); color: var(--ink); font-size: 13.5px;
    }
    .add-row { display: grid; grid-template-columns: 1fr 1fr 1.2fr auto; gap: 10px; margin-bottom: 18px; }
    .table-wrap { overflow-x: auto; }
    table { width: 100%; border-collapse: collapse; font-size: 13px; }
    th, td { padding: 10px; text-align: right; border-bottom: 1px solid var(--border); }
    th { color: var(--ink-muted); font-weight: 600; }
    .mono { font-family: ui-monospace, monospace; font-weight: 700; direction: ltr; text-align: left; }
    .muted { color: var(--ink-muted); font-size: 12.5px; }
    .actions-cell { display: flex; gap: 6px; }
    .danger { color: var(--bad); border-color: var(--bad); }
    .notice.ok { margin-top: 14px; padding: 10px 14px; border-radius: 10px; background: var(--good-soft); color: var(--good); font-size: 13px; font-weight: 600; }
    @media (max-width: 760px) { .add-row { grid-template-columns: 1fr; } }
  `]
})
export class AdminSettingsComponent implements OnInit {
  assistantCfg: Record<string, string> = {
    ASSISTANT_INFLATION_RATE: '14.5',
    ASSISTANT_DEBT_REF_RATE: '20.0',
    ASSISTANT_DEBT_MARGIN: '3.0',
    ASSISTANT_DTI_GREEN: '36',
    ASSISTANT_DTI_YELLOW: '43',
    ASSISTANT_DTI_ORANGE: '50',
    ASSISTANT_RET_FI: '21.0',
    ASSISTANT_RET_INDEX: '30.0',
    ASSISTANT_RET_GOLD: '15.0'
  };

  allSettings: SettingRow[] = [];
  newKey = '';
  newValue = '';
  newDesc = '';
  saving = false;
  message = '';

  constructor(private readonly api: ApiService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.getPublicSettings().subscribe({
      next: (pub) => {
        Object.keys(this.assistantCfg).forEach((k) => {
          if (pub[k] !== undefined) this.assistantCfg[k] = pub[k];
        });
      }
    });
    this.api.getAdminSettings().subscribe({
      next: (rows) => (this.allSettings = rows || []),
      error: () => {}
    });
  }

  saveAssistantDefaults(): void {
    this.saving = true;
    this.message = '';
    const keys = Object.keys(this.assistantCfg);
    let done = 0;
    for (const key of keys) {
      this.api.upsertAdminSetting({ key, value: String(this.assistantCfg[key] ?? ''), description: 'ثابت المساعد الاقتصادي' }).subscribe({
        next: () => {
          done++;
          if (done === keys.length) {
            this.saving = false;
            this.message = 'تم حفظ ثوابت المساعد الاقتصادي في قاعدة البيانات.';
            this.load();
          }
        },
        error: () => {
          this.saving = false;
        }
      });
    }
  }

  addOrUpdateCustom(): void {
    if (!this.newKey.trim()) return;
    this.api.upsertAdminSetting({ key: this.newKey.trim(), value: this.newValue, description: this.newDesc || null }).subscribe({
      next: () => {
        this.newKey = '';
        this.newValue = '';
        this.newDesc = '';
        this.load();
      }
    });
  }

  saveRow(row: SettingRow): void {
    this.api.upsertAdminSetting({ key: row.key, value: row.value, description: row.description }).subscribe({
      next: () => this.load()
    });
  }

  deleteRow(key: string): void {
    this.api.deleteAdminSetting(key).subscribe({
      next: () => this.load()
    });
  }
}
