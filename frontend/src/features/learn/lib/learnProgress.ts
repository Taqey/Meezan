import type { AcademyLesson, TrackId } from '../data/types';

export const LEARN_PROGRESS_STORAGE_KEY = 'meezan_academy_completed_v1';

export function readCompletedSlugs(storage?: Pick<Storage, 'getItem'>): string[] {
  const store = storage ?? (typeof window !== 'undefined' ? window.localStorage : undefined);
  if (!store) return [];
  try {
    const raw = store.getItem(LEARN_PROGRESS_STORAGE_KEY);
    if (!raw) return [];
    const parsed: unknown = JSON.parse(raw);
    if (!Array.isArray(parsed)) return [];
    return parsed.filter((item): item is string => typeof item === 'string' && item.length > 0);
  } catch {
    return [];
  }
}

export function writeCompletedSlugs(
  slugs: readonly string[],
  storage?: Pick<Storage, 'setItem'>
): void {
  const store = storage ?? (typeof window !== 'undefined' ? window.localStorage : undefined);
  if (!store) return;
  try {
    const unique = Array.from(new Set(slugs));
    store.setItem(LEARN_PROGRESS_STORAGE_KEY, JSON.stringify(unique));
  } catch {
    // Ignore quota or privacy mode errors
  }
}

export function toggleCompletedSlug(current: readonly string[], slug: string): string[] {
  if (current.includes(slug)) {
    return current.filter((item) => item !== slug);
  }
  return [...current, slug];
}

export function markSlugCompleted(current: readonly string[], slug: string): string[] {
  if (current.includes(slug)) return [...current];
  return [...current, slug];
}

export function computeCompletionStats(
  lessons: readonly AcademyLesson[],
  completedSlugs: readonly string[]
): {
  total: number;
  completed: number;
  percent: number;
  byTrack: Record<TrackId, { total: number; completed: number; percent: number }>;
} {
  const set = new Set(completedSlugs);
  const byTrack: Record<TrackId, { total: number; completed: number; percent: number }> = {
    'money-basics': { total: 0, completed: 0, percent: 0 },
    'egx-intro': { total: 0, completed: 0, percent: 0 },
    shariah: { total: 0, completed: 0, percent: 0 },
    fundamental: { total: 0, completed: 0, percent: 0 },
    technical: { total: 0, completed: 0, percent: 0 },
    'psychology-markets': { total: 0, completed: 0, percent: 0 },
  };

  let completed = 0;
  for (const lesson of lessons) {
    byTrack[lesson.trackId].total += 1;
    if (set.has(lesson.slug)) {
      completed += 1;
      byTrack[lesson.trackId].completed += 1;
    }
  }

  for (const key of Object.keys(byTrack) as TrackId[]) {
    const t = byTrack[key];
    t.percent = t.total > 0 ? Math.round((t.completed / t.total) * 100) : 0;
  }

  const total = lessons.length;
  const percent = total > 0 ? Math.round((completed / total) * 100) : 0;

  return { total, completed, percent, byTrack };
}
