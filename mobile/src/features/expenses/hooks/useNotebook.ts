import type { Day } from '@meezan/core/contracts/common/Day';
import { addDays } from '@meezan/core/money/dates/addDays';
import { useState } from 'react';
import { cairoToday } from '@/lib/dates/cairoToday';
import { guessCategory } from '@/lib/expenses/guessCategory';
import { useCategories } from '@/lib/expenses/useCategories';
import { newId } from '@/lib/ids/newId';
import { parseLine } from '@/lib/expenses/parseLine';
import type { NotebookLine } from '@/lib/expenses/parseLine';

export interface NotebookRow extends NotebookLine {
  id: string;
  on: Day;
  categoryId?: number;
}

/** Old expenses line by line. Every line keeps its day, its words and the kind that was guessed. */
export function useNotebook() {
  const { all } = useCategories();
  const [day, setDay] = useState(() => addDays(cairoToday(), -1));
  const [rows, setRows] = useState<NotebookRow[]>([]);
  const add = (lines: readonly string[]): number => {
    const made = lines.map(parseLine).filter((x): x is NotebookLine => x !== null);
    setRows((old) => [...old, ...made.map((x) => ({ ...x, id: newId(), on: day, categoryId: guessCategory(x.text, all)?.id }))]);
    return made.length;
  };
  return {
    day, setDay, rows, setRows, add,
    remove: (id: string) => setRows((old) => old.filter((x) => x.id !== id)),
    setKind: (id: string, categoryId: number) => setRows((old) => old.map((x) => (x.id === id ? { ...x, categoryId } : x))),
    complete: rows.length > 0 && rows.every((x) => x.categoryId !== undefined),
    total: rows.reduce((sum, x) => sum + x.amount, 0),
  };
}
