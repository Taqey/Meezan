import { alertPriceRange } from '@/features/watch/hooks/alertPriceRange';
import { planHtml } from '@/features/assistant/hooks/planHtml';

const page = { lang: 'ar' as const, title: 'خطتك', date: '', nature: 'متوازن', natureNote: '', amounts: [], heads: ['النوع'], rows: [{ color: '#2B6CD9', percent: 40, cells: ['<img src=x onerror=alert(1)>'] }], sections: [], legal: '' };

describe('the printed plan', () => {
  it('is Arabic, right to left, and loads nothing', () => {
    const html = planHtml({ ...page, rows: [] });
    expect(html).toContain('<html lang="ar" dir="rtl">');
    expect(html).not.toMatch(/https?:|src=|@import|url\(/);
  });

  it('never runs a name as code', () => {
    expect(planHtml(page)).not.toContain('<img');
  });
});

describe('the price of an alert', () => {
  it('starts beside the price now, with steps that fit it', () => {
    expect(alertPriceRange(129.97, 'priceAbove')).toEqual({ min: 130, max: 260, step: 1, start: 143 });
    expect(alertPriceRange(0.5, 'priceBelow')).toEqual({ min: 0.25, max: 0.5, step: 0.01, start: 0.45 });
  });
});
