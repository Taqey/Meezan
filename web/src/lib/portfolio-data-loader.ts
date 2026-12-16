import { readSheet } from 'read-excel-file/browser';
import { parsePriceSeriesFromRows, type PriceSeries } from '@/lib/portfolio-optimizer';

export const QUICK_PORTFOLIO_TICKERS = [
  'COMI', 'ADIB', 'TMGH', 'ABUK', 'SWDY', 'ETEL', 'EFID', 'CLHO', 'ALCN', 'HRHO',
];

export interface BuiltinHistoryPayload {
  updatedAt: string;
  fromDate: string;
  dates: string[];
  index: { code: string; name: string; pairs: Array<[number, number]> };
  stocks: Array<{ ticker: string; nameAr: string; sector: string; pairs: Array<[number, number]> }>;
}

export interface CatalogStock {
  ticker: string;
  nameAr: string;
  sector: string;
  series: PriceSeries;
}

export function parseCsvToRows(text: string): Record<string, unknown>[] {
  const clean = text.replace(/^\uFEFF/, '');
  const rows: string[][] = [];
  let row: string[] = [];
  let cell = '';
  let inQuotes = false;

  for (let i = 0; i < clean.length; i++) {
    const ch = clean[i];
    if (inQuotes) {
      if (ch === '"') {
        if (clean[i + 1] === '"') {
          cell += '"';
          i++;
        } else {
          inQuotes = false;
        }
      } else {
        cell += ch;
      }
    } else if (ch === '"') {
      inQuotes = true;
    } else if (ch === ',') {
      row.push(cell);
      cell = '';
    } else if (ch === '\r' || ch === '\n') {
      if (ch === '\r' && clean[i + 1] === '\n') i++;
      row.push(cell);
      cell = '';
      if (row.some((v) => v.trim() !== '')) rows.push(row);
      row = [];
    } else {
      cell += ch;
    }
  }
  if (cell.length > 0 || row.length > 0) {
    row.push(cell);
    if (row.some((v) => v.trim() !== '')) rows.push(row);
  }
  if (rows.length < 2) return [];
  const headers = rows[0].map((h) => h.trim());
  return rows.slice(1).map((vals) => {
    const obj: Record<string, unknown> = {};
    for (let j = 0; j < headers.length; j++) {
      if (headers[j]) obj[headers[j]] = vals[j] ?? '';
    }
    return obj;
  });
}

export async function readFileToSeries(file: File, sector?: string): Promise<PriceSeries> {
  const isCsv = file.name.toLowerCase().endsWith('.csv');
  let rows: Record<string, unknown>[];
  if (isCsv) {
    rows = parseCsvToRows(await file.text());
  } else {
    const matrix = await readSheet(file);
    if (matrix.length < 2) {
      rows = [];
    } else {
      const headers = matrix[0].map((h) => String(h ?? '').trim());
      rows = matrix.slice(1).map((vals) => {
        const obj: Record<string, unknown> = {};
        for (let j = 0; j < headers.length; j++) {
          if (!headers[j]) continue;
          const v = vals[j];
          obj[headers[j]] =
            v instanceof Date ? v.toISOString().slice(0, 10) : v ?? '';
        }
        return obj;
      });
    }
  }
  const baseName = file.name
    .replace(/\.(csv|xlsx|xls)$/i, '')
    .replace(/^بيانات تاريخية\s*-\s*/i, '')
    .trim();
  return parsePriceSeriesFromRows(baseName, rows, sector);
}

export async function loadBuiltinEgxHistory(): Promise<{
  indexSeries: PriceSeries;
  catalog: CatalogStock[];
  meta: { updatedAt: string; fromDate: string };
}> {
  const res = await fetch('/data/egx-history.json');
  if (!res.ok) throw new Error('تعذر تحميل بيانات السوق التاريخية.');
  const data: BuiltinHistoryPayload = await res.json();

  const hydratePoints = (pairs: Array<[number, number]>) =>
    pairs.map(([idx, close]) => ({ date: data.dates[idx], close }));

  const indexSeries: PriceSeries = {
    name: data.index.name,
    sector: 'Index',
    points: hydratePoints(data.index.pairs),
  };

  const catalog: CatalogStock[] = data.stocks.map((s) => ({
    ticker: s.ticker,
    nameAr: s.nameAr,
    sector: s.sector,
    series: {
      name: `${s.ticker} — ${s.nameAr}`,
      sector: s.sector,
      points: hydratePoints(s.pairs),
    },
  }));

  return {
    indexSeries,
    catalog,
    meta: { updatedAt: data.updatedAt, fromDate: data.fromDate },
  };
}
