import { describe, expect, it } from 'vitest';

interface Case {
  name: string;
  input: unknown;
  expected: unknown;
}

/** Compares like JSON: a missing property equals undefined, and numbers may differ by half a piaster. */
function expectClose(actual: unknown, expected: unknown, path: string): void {
  if (typeof expected === 'number') {
    expect(typeof actual, path).toBe('number');
    expect(Math.abs((actual as number) - expected), `${path}: ${String(actual)} instead of ${expected}`).toBeLessThanOrEqual(0.0051);
    return;
  }
  if (Array.isArray(expected)) {
    expect((actual as unknown[]).length, `${path}.length`).toBe(expected.length);
    expected.forEach((item, i) => expectClose((actual as unknown[])[i], item, `${path}[${i}]`));
    return;
  }
  if (expected !== null && typeof expected === 'object') {
    const plain = JSON.parse(JSON.stringify(actual)) as Record<string, unknown>;
    expect(Object.keys(plain).sort(), path).toEqual(Object.keys(expected).sort());
    for (const [key, value] of Object.entries(expected)) expectClose(plain[key], value, `${path}.${key}`);
    return;
  }
  expect(actual ?? null, path).toBe(expected);
}

export function runCases(cases: Record<string, Case[]>, rules: Record<string, (input: never) => unknown>): void {
  it('has a rule for every group and a group for every rule', () => {
    expect(Object.keys(rules).sort()).toEqual(Object.keys(cases).sort());
  });
  for (const [rule, list] of Object.entries(cases)) {
    describe(rule, () => {
      for (const { name, input, expected } of list) {
        it(name, () => expectClose(rules[rule]?.(input as never), expected, rule));
      }
    });
  }
}
