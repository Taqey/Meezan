import type { Answers } from '@/components/wizard/Wizard';
import { around } from '@/lib/format/around';
import type { ToolField } from './toolField';

type Ready = readonly number[] | { of: string; parts: readonly number[] };

/** Where the usual amounts are not near the example: each thing has its own prices in Egypt, or is a part of an earlier answer. */
const AMOUNTS: Record<string, Ready> = {
  'inst.d': { of: 'p', parts: [0.1, 0.2, 0.3, 0.5] }, 'inst.m': { of: 'p', parts: [0.05, 0.1, 0.15, 0.2] },
  'debt.m': { of: 'a', parts: [0.03, 0.05, 0.08, 0.1] }, 'debt.x': { of: 'm', parts: [0.1, 0.25, 0.5, 1] },
  'goal.h': { of: 't', parts: [0.1, 0.25, 0.5, 0.75] },
  'card.f': [50, 100, 200, 300],
  'cert.b': { of: 'a', parts: [0.92, 0.95, 0.97, 1] }, 'certloan.b': { of: 'c', parts: [0.92, 0.95, 0.97, 1] }, 'certloan.a': { of: 'b', parts: [0.25, 0.5, 0.75, 1] },
  'goldcert.b': [5700, 5800, 5900, 6000], 'goldcert.c': { of: 'b', parts: [0.92, 0.95, 0.97, 0.99] },
  'biz.b': [20, 50, 100, 200], 'biz.c': { of: 'b', parts: [1.2, 1.5, 2, 3] },
  'salary.b': { of: 'a', parts: [0.9, 1.1, 1.2, 1.3] },
  'runway.i': { of: 'm', parts: [0.25, 0.5, 0.75, 1] },
  'finish.t': { of: 'p', parts: [1.2, 1.3, 1.5, 1.7] },
  'abroad.c': [20000, 50000, 80000, 150000], 'abroad.f': { of: 'e', parts: [0.25, 0.5, 0.75, 1] },
  'wedding.f': [20000, 50000, 100000, 200000], 'wedding.g': [30000, 60000, 100000, 200000], 'wedding.h': [50000, 100000, 200000, 300000],
  'wedding.e': [30000, 60000, 100000, 150000], 'wedding.o': [5000, 10000, 20000, 40000], 'wedding.s': [10000, 30000, 50000, 100000],
  'season.a': [2000, 3000, 5000, 8000], 'season.c': [1000, 2000, 4000, 6000], 'season.e': [5000, 10000, 20000, 40000], 'season.g': [5000, 10000, 20000, 30000],
};

/** The ready amounts above the number pad: near what is known about this person, then near an earlier answer, then near the example. */
export function toolAmounts(tool: string, f: ToolField, answers: Answers, own: number): readonly number[] | undefined {
  if (f.mine && own > 0) return around(own);
  const ready = AMOUNTS[`${tool}.${f.key}`];
  if (!ready) return around(f.start);
  return 'of' in ready ? around(Number(answers[ready.of] ?? 0), ready.parts) : ready;
}
