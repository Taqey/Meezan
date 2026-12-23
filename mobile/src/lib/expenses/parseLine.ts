import { parseNumber } from '@/lib/format/parseNumber';

export interface NotebookLine {
  text: string;
  amount: number;
  /** Two numbers in one line: the user has to check which one is the price. */
  unsure: boolean;
}

/** Reads "قهوة 85": the number beside the currency, or the last one, is the price. */
export function parseLine(line: string): NotebookLine | null {
  const q = line.replace(/[٠-٩]/g, (d) => String('٠١٢٣٤٥٦٧٨٩'.indexOf(d))).replace(/٫/g, '.').replace(/(\d)[,٬](?=\d{3})/g, '$1');
  const numbers = [...q.matchAll(/\d+(?:\.\d+)?/g)];
  const marked = numbers.find((m) => /^\s*(جنيه|ج\.?م|egp|le)/i.test(q.slice(m.index + m[0].length)));
  const price = marked ?? numbers[numbers.length - 1];
  if (!price) return null;
  const amount = Math.round(parseNumber(price[0]) * 100) / 100;
  if (!amount) return null;
  const text = `${q.slice(0, price.index)} ${q.slice(price.index + price[0].length)}`.replace(/(^|\s)(جنيه|ج\.?م\.?|egp|le)(?=\s|$)/gi, ' ').replace(/(^|\s)[-:=]+(?=\s|$)/g, ' ').replace(/\s+/g, ' ').trim();
  return { text, amount, unsure: numbers.length > 1 && !marked };
}
