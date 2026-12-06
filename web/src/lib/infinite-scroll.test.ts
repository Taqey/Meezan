import { describe, expect, it } from 'vitest';
import {
  appendUniqueByKey,
  computeFundsInfiniteState,
  sliceLocalPages,
} from './infinite-scroll';

describe('infinite-scroll helpers', () => {
  it('appends new items while preserving order and removing duplicates by key', () => {
    const existing = [
      { id: 1, name: 'A' },
      { id: 2, name: 'B' },
    ];
    const incoming = [
      { id: 2, name: 'B-dup' },
      { id: 3, name: 'C' },
      { id: 4, name: 'D' },
    ];
    const merged = appendUniqueByKey(existing, incoming, (x) => x.id);
    expect(merged.map((x) => x.id)).toEqual([1, 2, 3, 4]);
    expect(merged[1].name).toBe('B');
  });

  it('requests backend pages while apiTotal is not yet exhausted, then appends Starta-only tail locally', () => {
    const apiItemsPage1 = Array.from({ length: 20 }, (_, i) => ({ slug: `api-${i + 1}` }));
    const startaOnly = Array.from({ length: 25 }, (_, i) => ({ slug: `starta-${i + 1}` }));

    const s1 = computeFundsInfiniteState({
      apiItems: apiItemsPage1,
      apiTotal: 35,
      startaOnlyItems: startaOnly,
      page: 1,
      pageSize: 20,
    });
    expect(s1.displayed).toHaveLength(20);
    expect(s1.totalCount).toBe(60);
    expect(s1.hasMore).toBe(true);
    expect(s1.needsBackendForPage(2)).toBe(true);

    const apiAll = Array.from({ length: 35 }, (_, i) => ({ slug: `api-${i + 1}` }));
    const s2 = computeFundsInfiniteState({
      apiItems: apiAll,
      apiTotal: 35,
      startaOnlyItems: startaOnly,
      page: 2,
      pageSize: 20,
    });
    expect(s2.displayed).toHaveLength(35);
    expect(s2.hasMore).toBe(true);
    expect(s2.needsBackendForPage(3)).toBe(false);

    const s3 = computeFundsInfiniteState({
      apiItems: apiAll,
      apiTotal: 35,
      startaOnlyItems: startaOnly,
      page: 3,
      pageSize: 20,
    });
    expect(s3.displayed).toHaveLength(55);
    expect(s3.displayed[35].slug).toBe('starta-1');
    expect(s3.hasMore).toBe(true);

    const s4 = computeFundsInfiniteState({
      apiItems: apiAll,
      apiTotal: 35,
      startaOnlyItems: startaOnly,
      page: 4,
      pageSize: 20,
    });
    expect(s4.displayed).toHaveLength(60);
    expect(s4.hasMore).toBe(false);
  });

  it('handles zero backend matches while still showing matching Starta-only funds', () => {
    const startaOnly = [{ slug: 'starta-1' }, { slug: 'starta-2' }];
    const state = computeFundsInfiniteState({
      apiItems: [],
      apiTotal: 0,
      startaOnlyItems: startaOnly,
      page: 1,
      pageSize: 20,
    });
    expect(state.displayed).toEqual(startaOnly);
    expect(state.totalCount).toBe(2);
    expect(state.hasMore).toBe(false);
  });

  it('slices local sorted/filtered lists in cumulative pageSize chunks', () => {
    const items = Array.from({ length: 45 }, (_, i) => i + 1);
    const p1 = sliceLocalPages(items, 1, 20);
    expect(p1.displayed).toHaveLength(20);
    expect(p1.hasMore).toBe(true);

    const p2 = sliceLocalPages(items, 2, 20);
    expect(p2.displayed).toHaveLength(40);
    expect(p2.hasMore).toBe(true);

    const p3 = sliceLocalPages(items, 3, 20);
    expect(p3.displayed).toHaveLength(45);
    expect(p3.hasMore).toBe(false);
  });
});
