import type { NoticeDto } from '@meezan/core/contracts/account/NoticeDto';
import type { NextStepDto } from '@meezan/core/contracts/assistant/NextStepDto';
import type { LimitWarningDto } from '@meezan/core/contracts/money/LimitWarningDto';
import { renderHook } from '@testing-library/react-native';
import { useStepText } from '@/components/money/useStepText';
import { useWarningText } from '@/components/money/useWarningText';
import { useNoticeText } from '@/features/notifications/hooks/useNoticeText';
import { ar } from '@/lib/i18n/ar';

const bare = (text: string) => text.replace(/[\u2066-\u2069\u200E\u200F]/g, '');
/** What a newer server could send. */
const newer = (value: object) => value as never;

describe('codes this version does not know', () => {
  it('reads an unknown step as "on track" instead of breaking home', async () => {
    const { result } = await renderHook(() => useStepText());
    expect(result.current(newer({ code: 'somethingNew' }) as NextStepDto)).toEqual({ title: ar['step.onTrack.title'], note: ar['step.onTrack.note'], action: ar['step.onTrack.action'] });
  });

  it('says something general for an unknown notice and warning', async () => {
    const notice = await renderHook(() => useNoticeText());
    expect(notice.result.current(newer({ code: 'somethingNew', link: 'home' }) as NoticeDto).title).toBe(ar['notices.other']);
    const warning = await renderHook(() => useWarningText());
    expect(bare(warning.result.current(newer({ code: 'somethingNew', over: 1, savingsExpected: 2, savingsTarget: 3 }) as LimitWarningDto))).toContain('2 بدل 3');
  });
});

describe('the extras notice', () => {
  it('follows what is left: nearly, used up, over', async () => {
    const { result } = await renderHook(() => useNoticeText());
    const title = (amount: number) => bare(result.current({ code: 'extrasNearLimit', amount, link: 'home' }).title);
    expect([title(120), title(0), title(-100)]).toEqual([ar['notices.extras'], ar['notices.extrasDone'], 'عدّيت حد الرفاهية بـ 100']);
  });
});
