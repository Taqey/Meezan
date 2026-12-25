import type { Href } from 'expo-router';
import { useMemo } from 'react';
import type { IconKind } from '@/components/ui/icons/iconKinds';
import { searchWords } from '@/lib/search/searchWords';
import { useLocale } from '@/providers/useLocale';
import { soonTools, toolGroups, toolPages } from './toolList';

export interface ToolEntry {
  key: string;
  icon: IconKind;
  title: string;
  note: string;
  href: Href;
  testID: string;
  /** Not open yet. */
  soon?: boolean;
  /** The name and the short line, ready for searching. */
  words: string;
}

export type ToolGroupKey = (typeof toolGroups)[number]['key'] | 'check';

export interface ToolGroup {
  key: ToolGroupKey;
  icon: IconKind;
  title: string;
  note: string;
  tools: ToolEntry[];
}

const ORDER: readonly ToolGroupKey[] = ['buy', 'borrow', 'save', 'work', 'duty', 'check'];

/** The tools by the question they answer, with their names in the person's language. */
export function useToolMenu(): ToolGroup[] {
  const { t } = useLocale();
  return useMemo(() => {
    const entry = (key: string, icon: IconKind, title: string, note: string, href: Href, testID: string): ToolEntry => ({ key, icon, title, note, href, testID, words: searchWords(`${title} ${note}`).join(' ') });
    return ORDER.map((key) => ({
      key, icon: `tools.${key}` as const, title: t(`decisions.group.${key}`), note: t(`decisions.group.${key}.note`),
      tools: [
        ...toolGroups.filter((g) => g.key === key).flatMap((g) => g.tools.map((x) => entry(x, x, t(`tool.${x}`), t(`tool.${x}.note`), `/decide/${x}`, `tool-${x}`))),
        ...toolPages.filter((g) => g.key === key).flatMap((g) => g.pages.map((x) => entry(x.key, x.key, t(`${x.key}.title`), t(`${x.key}.note`), x.href, `open-${x.key}`))),
        ...soonTools.filter((g) => g.key === key).flatMap((g) => g.tools.map((x) => ({ ...entry(x, x, t(`tool.${x}`), t(`tool.${x}.note`), '/decisions', `tool-${x}`), soon: true }))),
      ],
    }));
  }, [t]);
}
