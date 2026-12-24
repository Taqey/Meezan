import { dividendsOf } from './data/stockEvents';
import type { FundPickDto } from '@meezan/core/contracts/assistant/FundPickDto';
import type { Bucket } from '@meezan/core/contracts/assistant/Bucket';
import type { Lang } from '@meezan/core/contracts/common/Lang';
import type { Day } from '@meezan/core/contracts/common/Day';
import type { ChartDto } from '@meezan/core/contracts/market/ChartDto';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { FairValueDto } from '@meezan/core/contracts/market/FairValueDto';
import type { FundCategoryDto } from '@meezan/core/contracts/market/FundCategoryDto';
import type { FundDetailDto } from '@meezan/core/contracts/market/FundDetailDto';
import type { FundRowDto } from '@meezan/core/contracts/market/FundRowDto';
import type { FundSort } from '@meezan/core/contracts/market/FundSort';
import type { MapTileDto } from '@meezan/core/contracts/market/MapTileDto';
import type { SectorMediansDto } from '@meezan/core/contracts/market/SectorMediansDto';
import type { ShariahReportDto } from '@meezan/core/contracts/market/ShariahReportDto';
import type { ShariahState } from '@meezan/core/contracts/market/ShariahState';
import type { StockDetailDto } from '@meezan/core/contracts/market/StockDetailDto';
import type { StockFacetsDto } from '@meezan/core/contracts/market/StockFacetsDto';
import type { StockRowDto } from '@meezan/core/contracts/market/StockRowDto';
import type { StockSort } from '@meezan/core/contracts/market/StockSort';
import type { StockRisk } from '@meezan/core/tools/StockRisk';
import { addDays } from '@meezan/core/money/dates/addDays';
import type { StockRefusal } from '@meezan/core/contracts/market/StockRefusal';
import raw from './data/market.json';
import refusals from './data/refusals.json';
import { fundTree, passiveLeaves } from './data/fundTree';

type Nil<T> = T | null;
type Cell = Nil<string | number> | unknown[];

const real = (v: Cell | undefined): number | undefined => (typeof v === 'number' ? v : undefined);
const data = raw as unknown as {
  sectors: [number, string, string, string][]; stocks: Cell[][]; funds: Cell[][]; rec: Record<string, string[]>[]; indices: [string, string, string, number, Nil<number>, Nil<number>][];
  notes: string[]; standards: [string, number, number][]; marketVariance: number; history: Record<string, [number, number, number, string]>;
};

export interface Stock {
  ticker: string; name: Record<Lang, string>; sectorId: number; price?: number; change?: number; indices: string[]; logo?: string; oddUnit: boolean;
  eps?: number; bvps?: number; pe?: number; pb?: number; peg?: number; earnings?: number; revenue?: number; high?: number; low?: number; open?: number; cap?: number; graham?: number;
  income?: number; debt?: number; standards: number[]; opinions: [string, string | null, number][]; active?: number; board: boolean; levels?: number[]; risk?: [number, number, number, number]; state: ShariahState; official?: number;
}

const compliant = (v: string | null) => /^(compliant|halal)$/i.test((v ?? '').replace(/[-_ ]/g, ''));
const against = (v: string | null) => /^(noncompliant|haram)$/i.test((v ?? '').replace(/[-_ ]/g, ''));

/** The same list as ShariahBoards on the server. */
const BOARDS = ['ADIB', 'SAUD', 'FAIT', 'FAITA', 'ATLC', 'AMIA'];

export const stocks: Stock[] = data.stocks.map((r) => {
  const at = (i: number) => real(r[i]);
  const opinions = (r[25] ?? []) as [string, string | null, number][];
  const standards = (r[24] ?? []) as number[];
  const activity = at(28) ?? at(26);
  const yes = opinions.some((o) => compliant(o[1])) || (r[9] !== 0 && standards.includes(1));
  return {
    ticker: String(r[0]), name: { ar: String(r[1]), en: String(r[2]) }, sectorId: at(3) ?? 0, price: at(4), change: at(5), indices: r[6] as string[], logo: r[7] ? `/logos/stocks/${String(r[0])}.webp` : undefined, oddUnit: r[8] === 1 || (at(12) ?? 9) < 1,
    eps: at(10), bvps: at(11), pe: at(12), pb: at(13), peg: at(14), earnings: at(15), revenue: at(16), high: at(17), low: at(18), open: at(19), cap: at(20), graham: at(21),
    income: at(22), debt: at(23), standards, opinions, active: activity, board: r[27] === 1 || BOARDS.includes(String(r[0])), levels: (r[29] as number[] | null) ?? undefined, risk: (r[30] as [number, number, number, number] | null) ?? undefined,
    state: yes || BOARDS.includes(String(r[0])) ? 'compliant' : r[9] === 0 || opinions.some((o) => against(o[1])) ? 'nonCompliant' : 'unknown',
  };
});

export interface Fund {
  code: string; name: Record<Lang, string>; category: string; shariah: boolean; price?: number; change?: number; fee?: number; manager: Record<Lang, string>; logo?: string;
}

export const funds: Fund[] = data.funds.map((r) => ({
  code: String(r[0]), name: { ar: String(r[1]), en: String(r[2]) }, category: r[3] === 'eq-passive' ? (passiveLeaves[String(r[0])] ?? 'equity-passive') : r[3] === 'eq-other' ? 'eq-active' : String(r[3]), shariah: r[4] === 1, price: real(r[5]) || undefined, change: real(r[6]), fee: real(r[13]), manager: { ar: String(r[16] ?? ''), en: String(r[17] ?? '') }, logo: r[18] ? `/logos/${String(r[18])}.webp` : undefined,
}));

export const stockOf = (ticker: string) => stocks.find((s) => s.ticker === ticker);
export const fundOf = (code: string) => funds.find((f) => f.code === code);
export const sectors = data.sectors.map(([id, ar, en, icon]) => ({ id, name: { ar, en }, icon }));
export const indices = data.indices.map(([code, ar, en, count, value, change]) => ({ code, name: { ar, en }, count, value: value ?? undefined, change: change ?? undefined }));
export const marketVariance = data.marketVariance;
/** About the average between large shares, worked out on 2026-12-24. */
export const marketCorrelation = 0.25;

/** Search ignores the letters people write in more than one way. */
export const plain = (text: string) => text.toLowerCase().replace(/[أإآ]/g, 'ا').replace(/ة/g, 'ه').replace(/ى/g, 'ي').replace(/[\u064B-\u0652]/g, '').trim();
const round2 = (v: number) => Math.round(v * 100) / 100;

export function fairOf(s: Stock): FairValueDto[] {
  if (!s.price || s.oddUnit) return [];
  const price = s.price;
  const gap = (value: number) => Math.round((price / value - 1) * 1000) / 10;
  const out: FairValueDto[] = [];
  if (s.peg && s.peg > 0 && (s.earnings ?? 0) > 0) { const value = round2(price / s.peg); out.push({ method: 'peg', value, gapPct: gap(value), growthPct: s.earnings }); }
  if (s.graham && s.graham > 0) out.push({ method: 'graham', value: s.graham, gapPct: gap(s.graham) });
  return out;
}

const peOf = (s: Stock) => (s.pe && s.pe > 0 && !s.oddUnit ? s.pe : undefined);

export interface StockFilter {
  q?: string; shariah?: boolean; sectorId: number[]; index?: string; size: string[]; fair?: string; profit?: string;
}

const sizeOf = (s: Stock) => (!s.cap ? undefined : s.cap >= 1e10 ? 'large' : s.cap >= 1e9 ? 'medium' : 'small');
const tests: { [K in keyof StockFilter]-?: (s: Stock, f: StockFilter) => boolean } = {
  q: (s, f) => { const q = plain(f.q ?? ''); return !q || [s.ticker, s.name.ar, s.name.en].some((x) => plain(x).includes(q)); },
  shariah: (s, f) => !f.shariah || s.state === 'compliant',
  sectorId: (s, f) => !f.sectorId.length || f.sectorId.includes(s.sectorId),
  index: (s, f) => !f.index || s.indices.includes(f.index),
  size: (s, f) => !f.size.length || f.size.includes(sizeOf(s) ?? ''),
  fair: (s, f) => { if (!f.fair) return true; const gap = fairOf(s)[0]?.gapPct; return gap !== undefined && (f.fair === 'below' ? gap < 0 : gap > 0); },
  profit: (s, f) => { if (!f.profit) return true; return s.eps !== undefined && (f.profit === 'profit' ? s.eps > 0 : s.eps < 0); },
};
const passes = (s: Stock, f: StockFilter, skip?: keyof StockFilter) => (Object.keys(tests) as (keyof StockFilter)[]).every((k) => k === skip || tests[k](s, f));

function metricOf(s: Stock, sort: StockSort): number | undefined {
  return sort === 'size' ? s.cap : sort === 'pe' ? peOf(s) : sort === 'fairValue' ? fairOf(s)[0]?.gapPct : sort === 'rise' || sort === 'fall' ? s.change : undefined;
}

export function listStocks(f: StockFilter, sort: StockSort, lang: Lang): Stock[] {
  const down = sort === 'rise' || sort === 'size' ? -1 : 1;
  const byName = new Intl.Collator(lang);
  return stocks.filter((s) => passes(s, f)).sort((a, b) => {
    const [x, y] = [metricOf(a, sort), metricOf(b, sort)];
    if (sort !== 'name' && x !== y) { if (x === undefined) return 1; if (y === undefined) return -1; return (x - y) * down; }
    return byName.compare(a.name[lang], b.name[lang]);
  });
}

export function stockRow(s: Stock, lang: Lang, sort: StockSort = 'name'): StockRowDto {
  const plainSort = sort === 'name' || sort === 'rise' || sort === 'fall';
  return { ticker: s.ticker, name: s.name[lang], logo: s.logo, price: s.price, changePct: s.change, metric: plainSort ? undefined : metricOf(s, sort), fairMethod: sort === 'fairValue' ? fairOf(s)[0]?.method : undefined };
}

export function facetsOf(f: StockFilter, lang: Lang): StockFacetsDto {
  const pool = (skip: keyof StockFilter) => stocks.filter((s) => passes(s, f, skip));
  const count = (skip: keyof StockFilter, keys: string[], of: (s: Stock) => string | string[] | undefined) => {
    const list = pool(skip);
    return keys.map((key) => ({ key, count: list.filter((s) => { const v = of(s); return Array.isArray(v) ? v.includes(key) : v === key; }).length }));
  };
  const here = stocks.filter((s) => passes(s, { ...f, size: [], fair: undefined, profit: undefined }));
  return {
    shariah: pool('shariah').filter((s) => s.state === 'compliant').length,
    size: count('size', ['large', 'medium', 'small'], sizeOf),
    fair: count('fair', ['below', 'above'], (s) => { const g = fairOf(s)[0]?.gapPct; return g === undefined ? undefined : g < 0 ? 'below' : 'above'; }),
    profit: count('profit', ['profit', 'loss'], (s) => (s.eps === undefined ? undefined : s.eps > 0 ? 'profit' : 'loss')),
    index: count('index', ['EGX30', 'EGX 33', 'EGX70', 'EGX100'], (s) => s.indices).map((x) => ({ ...x, name: x.key.replace(/^EGX ?/, 'EGX ') })),
    sector: count('sectorId', sectors.map((x) => String(x.id)), (s) => String(s.sectorId)).map((x) => ({ ...x, name: sectors.find((q) => String(q.id) === x.key)?.name[lang] })),
    withoutFairValue: here.filter((s) => !fairOf(s).length).length, withoutPe: here.filter((s) => peOf(s) === undefined).length, withoutSize: here.filter((s) => !s.cap).length, withoutProfit: here.filter((s) => s.eps === undefined).length,
  };
}

const HISTORY_START: Day = '2015-01-01';
const decoded = new Map<string, { day: Day; value: number }[]>();

function historyOf(key: string) {
  const known = decoded.get(key);
  if (known) return known;
  const r = data.history[key];
  const out: { day: Day; value: number }[] = [];
  if (r) {
    const bytes = atob(r[3]);
    let day = r[0];
    for (let i = 0; i < bytes.length; i += 4) {
      day += bytes.charCodeAt(i) * 256 + bytes.charCodeAt(i + 1);
      out.push({ day: addDays(HISTORY_START, day), value: round2(r[1] + ((bytes.charCodeAt(i + 2) + bytes.charCodeAt(i + 3) * 256) / 65535) * (r[2] - r[1])) });
    }
  }
  decoded.set(key, out);
  return out;
}

const SPAN: Partial<Record<ChartRange, number>> = { week: 7, month: 30, sixMonths: 182, year: 365, threeYears: 1095, fiveYears: 1826 };

export function chartOf(key: string, range: ChartRange): ChartDto | undefined {
  const all = historyOf(key);
  const last = all[all.length - 1];
  if (!last || all.length < 2) return undefined;
  if (range === 'day') { const before = all[all.length - 2] ?? last; return { range, changePct: round2((last.value / before.value - 1) * 100), low: Math.min(last.value, before.value), high: Math.max(last.value, before.value), t: [before.day, last.day], v: [before.value, last.value] }; }
  const from = range === 'thisYear' ? `${last.day.slice(0, 4)}-01-01` : addDays(last.day, -(SPAN[range] ?? 365));
  const slack = range === 'week' || range === 'month' ? 1 : 26;
  if ((all[0]?.day ?? '') > addDays(from, slack)) return undefined;
  const list = all.filter((p) => p.day >= from);
  const first = list[0];
  if (!first || list.length < 2) return undefined;
  const values = list.map((p) => p.value);
  return { range, changePct: Math.round((last.value / first.value - 1) * 1000) / 10, low: Math.min(...values), high: Math.max(...values), t: list.map((p) => p.day), v: values };
}

const RANGES: ChartRange[] = ['day', 'week', 'month', 'sixMonths', 'thisYear', 'year', 'threeYears', 'fiveYears'];
export const rangesOf = (key: string, always: ChartRange[]): ChartRange[] => RANGES.filter((r) => always.includes(r) || (r !== 'day' && chartOf(key, r) !== undefined));

export function stockDetail(s: Stock, lang: Lang): StockDetailDto {
  const sector = sectors.find((x) => x.id === s.sectorId);
  const [s2, s1, pivot, r1, r2] = s.levels ?? [];
  return {
    ticker: s.ticker, name: s.name[lang], logo: s.logo, sector: sector?.name[lang], sectorId: sector?.id, isFinancial: sector?.icon === 'landmark', indices: s.indices, price: s.price, changePct: s.change, open: s.open, high: s.high, low: s.low,
    pe: s.oddUnit ? undefined : s.pe, peg: s.peg, pb: s.oddUnit ? undefined : s.pb, eps: s.eps, bvps: s.bvps, earningsGrowth: s.earnings, revenueGrowth: s.revenue, marketCap: s.cap, fair: fairOf(s),
    levels: s2 !== undefined && s1 !== undefined && pivot !== undefined && r1 !== undefined && r2 !== undefined ? { s2, s1, pivot, r1, r2 } : undefined, shariah: s.state, hasBoard: s.board || undefined, growthAsOf: '2026-12-03', dividends: dividendsOf(s.ticker, s.price), chartRanges: rangesOf(`s:${s.ticker}`, ['day']),
  };
}

const SOURCES: Record<string, Record<Lang, string>> = {
  HalalBourse: { ar: 'بورصة حلال', en: 'Halal Bourse' }, Musaffa: { ar: 'مصفّى', en: 'Musaffa' }, Kashif: { ar: 'كاشف', en: 'Kashif' }, FaisalBank: { ar: 'بنك فيصل الإسلامي', en: 'Faisal Islamic Bank' }, EGX33: { ar: 'مؤشر EGX 33', en: 'EGX 33 index' },
  AlRajhi: { ar: 'الراجحي المالية', en: 'Al Rajhi Capital' }, Yaqeen: { ar: 'يقين', en: 'Yaqeen' }, HalalInvest: { ar: 'حلال إنفست', en: 'Halal Invest' }, Thndr: { ar: 'ثندر', en: 'Thndr' }, Osoul: { ar: 'أسطول', en: 'Ostoul' }, Ostoul: { ar: 'أسطول', en: 'Ostoul' },
};
const STANDARDS: Record<string, Record<Lang, string>> = { egx33: { ar: 'EGX 33', en: 'EGX 33' }, dfm: { ar: 'سوق دبي المالي', en: 'Dubai Financial Market' }, aaoifi: { ar: 'أيوفي (AAOIFI)', en: 'AAOIFI' }, sp: { ar: 'S&P Shariah', en: 'S&P Shariah' }, klsi: { ar: 'بورصة ماليزيا', en: 'Bursa Malaysia' }, scholars: { ar: 'علماء أفراد', en: 'Individual scholars' } };

export function shariahOf(s: Stock, lang: Lang): ShariahReportDto {
  if (s.board) return { state: s.state, decidedBy: [], hasBoard: true, standards: [], opinions: [] };
  const sources = s.opinions.filter((o) => compliant(o[1])).map((o) => SOURCES[o[0]]?.[lang] ?? o[0]);
  const passed = s.standards.map((r, i) => (r === 1 ? STANDARDS[data.standards[i]?.[0] ?? '']?.[lang] : undefined)).filter((x) => x !== undefined);
  return {
    state: s.state, decidedBy: s.state === 'compliant' ? (sources.length ? sources : passed) : [], hasBoard: false, activityOk: s.active === undefined ? undefined : s.active === 1, prohibitedIncome: s.income, interestDebt: s.debt,
    standards: s.standards.length ? data.standards.map(([key, maxIncome, maxDebt], i) => ({ key, result: s.standards[i] === 1 ? 'pass' : s.standards[i] === 2 ? 'noData' : 'fail', maxIncome: maxIncome || undefined, maxDebt })) : [],
    opinions: s.opinions.map(([source, state, note]) => ({ source: SOURCES[source]?.[lang] ?? source, state: compliant(state) ? 'compliant' : against(state) ? 'nonCompliant' : /^(doubtful|mixed)$/i.test(state ?? '') ? 'mixed' : 'unknown', note: lang === 'ar' ? data.notes[note] : undefined })),
  };
}

export function mediansOf(s: Stock, lang: Lang): SectorMediansDto {
  const list = stocks.filter((x) => x.sectorId === s.sectorId);
  const middle = (of: (x: Stock) => number | undefined) => { const v = list.map(of).filter((x): x is number => x !== undefined && x > 0).sort((a, b) => a - b); if (v.length < 5) return undefined; const m = v.length >> 1; return round2(v.length % 2 ? (v[m] ?? 0) : ((v[m - 1] ?? 0) + (v[m] ?? 0)) / 2); };
  return { sector: sectors.find((x) => x.id === s.sectorId)?.name[lang] ?? '', stocks: list.length, pe: middle((x) => x.pe), peg: middle((x) => x.peg), pb: middle((x) => x.pb) };
}

const weighted = (list: Stock[]) => { const total = list.reduce((a, s) => a + (s.cap ?? 0), 0); return total ? round2(list.reduce((a, s) => a + (s.cap ?? 0) * (s.change ?? 0), 0) / total) : undefined; };
const inSector = (id: number) => stocks.filter((s) => s.sectorId === id);
export const sectorRows = (lang: Lang) => sectors.map((x) => ({ id: x.id, name: x.name[lang], icon: x.icon, stocks: inSector(x.id).length, changePct: weighted(inSector(x.id)) }));

export function mapOf(of: string, lang: Lang): MapTileDto[] {
  if (of === 'indices') return indices.map((i) => ({ key: i.code, name: i.name[lang], size: i.count, changePct: i.change }));
  if (of === 'sectors') return sectorRows(lang).map((x) => ({ key: String(x.id), name: x.name, size: inSector(x.id).reduce((a, s) => a + (s.cap ?? 0), 0), changePct: x.changePct }));
  const [kind, id = ''] = of.split(/:(.*)/);
  return (kind === 'index' ? stocks.filter((s) => s.indices.includes(id)) : inSector(Number(id))).map((s) => ({ key: s.ticker, name: s.name[lang], size: s.cap ?? 0, changePct: s.change }));
}

/** Every category under a slug, itself included. */
const under = (slug: string): string[] => (slug === 'eq-all' ? ['eq-active', ...under('equity-passive'), ...under('eq-sector')] : [slug, ...fundTree.filter((n) => n.parent === slug && n.slug !== 'eq-all').flatMap((n) => under(n.slug))]);
export const fundsIn = (slug?: string) => { if (!slug) return funds; const all = under(slug); return funds.filter((f) => all.includes(f.category)); };

export function fundCategories(lang: Lang): FundCategoryDto[] {
  return fundTree.map((n) => { const list = fundsIn(n.slug === 'equity' ? 'eq-all' : n.slug); return { slug: n.slug, parent: n.parent, name: n.name[lang], note: n.note?.[lang], count: list.length, shariahCount: list.filter((f) => f.shariah).length }; });
}

/** This year by the rule of the server: from its first price of the year, or from the first one we have. */
const ytdOf = (f: Fund) => { const all = historyOf(`f:${f.code}`); const last = all.at(-1); const first = last && all.find((p) => p.day >= `${last.day.slice(0, 4)}-01-01`); return first && last && first !== last ? Math.round((last.value / first.value - 1) * 1000) / 10 : undefined; };
const fundMetric = (f: Fund, sort: FundSort) => (sort === 'fee' ? f.fee : ytdOf(f));
export function sortFunds(list: Fund[], sort: FundSort, lang: Lang): Fund[] {
  const byName = new Intl.Collator(lang);
  const down = sort === 'fee' ? 1 : -1;
  return [...list].sort((a, b) => { const [x, y] = [fundMetric(a, sort), fundMetric(b, sort)]; if (sort !== 'name' && x !== y) { if (x === undefined) return 1; if (y === undefined) return -1; return (x - y) * down; } return byName.compare(a.name[lang], b.name[lang]); });
}
export const fundRow = (f: Fund, lang: Lang, sort: FundSort = 'name'): FundRowDto => ({ code: f.code, name: f.name[lang], logo: f.logo, metric: fundMetric(f, sort) });
export const fundMatches = (f: Fund, q: string) => { const t = plain(q); return !t || [f.code, f.name.ar, f.name.en].some((x) => plain(x).includes(t)); };
export const fundPick = (f: Fund, lang: Lang): FundPickDto => ({ code: f.code, name: f.name[lang], logo: f.logo, returnYtd: ytdOf(f) });

export function fundDetail(f: Fund, lang: Lang): FundDetailDto {
  return { code: f.code, name: f.name[lang], logo: f.logo, category: fundTree.find((n) => n.slug === f.category)?.name[lang] ?? (lang === 'ar' ? 'أسهم' : 'Stocks'), price: f.price, priceOn: historyOf(`f:${f.code}`).at(-1)?.day, changePct: f.change, returnYtd: ytdOf(f), fee: f.fee, manager: f.manager[lang], currency: f.category === 'fi-usd' ? 'USD' : f.category === 'fi-eur' ? 'EUR' : 'EGP', isShariah: f.shariah, chartRanges: rangesOf(`f:${f.code}`, ['day']) };
}

export const picksFor = (bucket: Bucket, shariahOnly: boolean, lang: Lang): FundPickDto[] => (data.rec[shariahOnly ? 1 : 0]?.[bucket] ?? []).map(fundOf).filter((f): f is Fund => f !== undefined).slice(0, 6).map((f) => fundPick(f, lang));

const REFUSALS = refusals as Record<string, StockRefusal>;
export const refusalOf = (ticker: string): StockRefusal => REFUSALS[ticker] ?? 'noHistory';

export function riskOf(ticker: string): StockRisk | undefined {
  const s = stockOf(ticker);
  if (!s?.risk || !s.price) return undefined;
  const [expectedReturn, volatility, beta, residualVariance] = s.risk;
  return { ticker, price: s.price, expectedReturn, volatility, beta, residualVariance };
}
