export type Answer = string | number;

interface Base {
  key: string;
  title: string;
  note?: string;
}

export type Question = Base & (
  | { kind: 'amount'; unit?: string; quick?: readonly number[]; /** Zero is a real answer. */ zeroOk?: boolean; extra?: string }
  | { kind: 'weight'; unit: string; quick?: readonly number[] }
  | { kind: 'slider'; min: number; max: number; step: number; unit: string }
  | { kind: 'month' }
  | { kind: 'day' }
  | { kind: 'choice'; options: readonly { value: Answer; title: string; note?: string }[] }
  | { kind: 'text'; label: string }
);
