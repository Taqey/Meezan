import { toolFields } from '@/features/decisions/hooks/toolFields';
import { toolGroups, toolPages } from '@/features/decisions/hooks/toolList';
import { renderHook } from '@testing-library/react-native';
import { useToolMenu } from '@/features/decisions/hooks/useToolMenu';
import { searchWords } from '@/lib/search/searchWords';
import { ar } from '@/lib/i18n/ar';
import { en } from '@/lib/i18n/en';

describe('decision tools', () => {
  const tools = toolGroups.flatMap((g) => [...g.tools]);

  it('has the first eleven tools and fifteen more, each once', () => {
    expect(tools).toHaveLength(26);
    expect(new Set(tools).size).toBe(26);
  });

  it('has a name, a question and an explanation for everything it asks', () => {
    const wanted = tools.flatMap((tool) => [`tool.${tool}`, `tool.${tool}.note`, `tool.${tool}.how`, ...toolFields[tool].flatMap((f) => f.kind === 'purpose' ? ['purpose', 'purpose.q'] : [`tool.${tool}.${f.key}`, `tool.${tool}.${f.key}.q`])]);
    expect(wanted.filter((key) => !(key in ar))).toEqual([]);
  });

  it('lists the pages of their own with a title and a note', () => {
    const pages = toolPages.flatMap((g) => [...g.pages]);
    expect(pages.flatMap((p) => [`${p.key}.title`, `${p.key}.note`]).filter((key) => !(key in ar))).toEqual([]);
  });

  it('puts every tool and page in one category, and finds it by its name', async () => {
    const { result } = await renderHook(() => useToolMenu());
    const all = result.current.flatMap((g) => g.tools);
    expect(result.current.map((g) => g.key)).toEqual(['buy', 'borrow', 'save', 'work', 'duty', 'check']);
    expect(all).toHaveLength(26 + toolPages.flatMap((g) => [...g.pages]).length);
    const find = (text: string) => all.filter((x) => searchWords(text).every((w) => x.words.includes(w))).map((x) => x.key);
    expect([find('الزكاة').includes('zak'), find('قسط').includes('inst'), find('كلام مش موجود')]).toEqual([true, true, []]);
  });

  it('has no untranslated text left', () => {
    expect(Object.entries(en).filter(([, text]) => text.includes('??') || (/[\u0600-\u06FF]/.test(text) && text !== 'عربي')).map(([key]) => key)).toEqual([]);
  });
});
