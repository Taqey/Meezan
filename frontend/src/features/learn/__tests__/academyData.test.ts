import { describe, expect, it } from 'vitest';
import { GLOSSARY_TERMS } from '../data/glossaryData';
import { ACADEMY_LESSONS, findLessonBySlug, getLessonsByTrack } from '../data/lessonsData';
import { ACADEMY_TRACKS } from '../data/tracksData';
import {
  computeCompletionStats,
  markSlugCompleted,
  readCompletedSlugs,
  toggleCompletedSlug,
  writeCompletedSlugs,
} from '../lib/learnProgress';

describe('Academy tracks, lessons & glossary data', () => {
  it('defines all 6 core tracks with unique IDs and sequential orders', () => {
    expect(ACADEMY_TRACKS).toHaveLength(6);
    const ids = new Set(ACADEMY_TRACKS.map((t) => t.id));
    expect(ids.size).toBe(6);
    expect(ACADEMY_TRACKS.map((t) => t.order)).toEqual([1, 2, 3, 4, 5, 6]);
  });

  it('has unique lesson slugs and covers every track with 3 parts + 2 quiz questions each', () => {
    expect(ACADEMY_LESSONS.length).toBeGreaterThanOrEqual(18);
    const slugs = new Set(ACADEMY_LESSONS.map((l) => l.slug));
    expect(slugs.size).toBe(ACADEMY_LESSONS.length);

    for (const track of ACADEMY_TRACKS) {
      const list = getLessonsByTrack(track.id);
      expect(list.length).toBeGreaterThanOrEqual(3);
    }

    for (const lesson of ACADEMY_LESSONS) {
      expect(lesson.parts).toHaveLength(3);
      expect(lesson.quiz).toHaveLength(2);
      expect(lesson.takeaways.length).toBeGreaterThanOrEqual(3);
      expect(findLessonBySlug(lesson.slug)?.slug).toBe(lesson.slug);
      for (const q of lesson.quiz) {
        expect(q.options).toHaveLength(3);
        expect(q.correctIndex).toBeGreaterThanOrEqual(0);
        expect(q.correctIndex).toBeLessThanOrEqual(2);
      }
    }
  });

  it('has glossary terms with unique IDs and concrete EGP numeric examples', () => {
    expect(GLOSSARY_TERMS.length).toBeGreaterThanOrEqual(18);
    const ids = new Set(GLOSSARY_TERMS.map((g) => g.id));
    expect(ids.size).toBe(GLOSSARY_TERMS.length);

    for (const term of GLOSSARY_TERMS) {
      expect(term.term.length).toBeGreaterThan(3);
      expect(term.egpExample).toMatch(/\d/);
    }
  });
});

describe('Academy localStorage progress helpers', () => {
  it('reads, writes, toggles, and computes completion stats accurately', () => {
    const store = new Map<string, string>();
    const fakeStorage = {
      getItem: (k: string) => store.get(k) ?? null,
      setItem: (k: string, v: string) => {
        store.set(k, v);
      },
    };

    expect(readCompletedSlugs(fakeStorage)).toEqual([]);

    const firstSlug = ACADEMY_LESSONS[0].slug;
    const secondSlug = ACADEMY_LESSONS[1].slug;

    const added = markSlugCompleted([], firstSlug);
    expect(added).toEqual([firstSlug]);
    expect(markSlugCompleted(added, firstSlug)).toEqual([firstSlug]);

    const toggledOn = toggleCompletedSlug(added, secondSlug);
    expect(toggledOn).toEqual([firstSlug, secondSlug]);
    writeCompletedSlugs(toggledOn, fakeStorage);
    expect(readCompletedSlugs(fakeStorage)).toEqual([firstSlug, secondSlug]);

    const stats = computeCompletionStats(ACADEMY_LESSONS, toggledOn);
    expect(stats.completed).toBe(2);
    expect(stats.total).toBe(ACADEMY_LESSONS.length);
    expect(stats.byTrack['money-basics'].completed).toBe(2);

    const toggledOff = toggleCompletedSlug(toggledOn, firstSlug);
    expect(toggledOff).toEqual([secondSlug]);
  });
});
