import type { AlertDto } from '@meezan/core/contracts/account/AlertDto';
import type { FavouriteKind } from '@meezan/core/contracts/account/FavouriteKind';
import type { ChartRange } from '@meezan/core/contracts/market/ChartRange';
import type { FundSort } from '@meezan/core/contracts/market/FundSort';
import type { OptimizeBody } from '@meezan/core/contracts/market/OptimizeBody';
import type { PurificationBody } from '@meezan/core/contracts/market/PurificationBody';
import type { StockSort } from '@meezan/core/contracts/market/StockSort';
import type { StockRisk } from '@meezan/core/tools/StockRisk';
import type { RankBody } from '@meezan/core/contracts/market/RankBody';
import type { RefusedStockDto } from '@meezan/core/contracts/market/RefusedStockDto';
import { rankStocks } from '@meezan/core/tools/rankStocks';
import { toModelRate } from '@meezan/core/tools/yearlyRate';
import { optimizePortfolio } from '@meezan/core/tools/optimizePortfolio';
import { purification } from '@meezan/core/tools/purification';
import { aboutFund } from '../data/fundAbout';
import { comingOf, eventsOf } from '../data/stockEvents';
import { goldChart, goldNow } from '../gold';
import { chartOf, facetsOf, fundCategories, fundDetail, fundMatches, fundOf, fundPick, fundRow, fundsIn, indices, listStocks, mapOf, marketCorrelation, marketVariance, rangesOf, mediansOf, refusalOf, riskOf, sectorRows, shariahOf, sortFunds, stockDetail, stockOf, stockRow } from '../market';
import type { StockFilter } from '../market';
import type { MockRequest, MockRoutes } from '../MockContext';
import { MockError } from '../MockError';

const missing = (r: MockRequest) => new MockError(404, { ar: 'مش موجود.', en: 'Not found.' }, r.lang, 'notFound');
const stock = (r: MockRequest) => { const s = stockOf(r.params[0] ?? ''); if (!s) throw missing(r); return s; };
const fund = (r: MockRequest) => { const f = fundOf(r.params[0] ?? ''); if (!f) throw missing(r); return f; };
const filterOf = ({ query: q }: MockRequest): StockFilter => ({ q: q.get('q') ?? undefined, shariah: q.get('shariah') === 'true', sectorId: q.getAll('sectorId').map(Number), index: q.get('index') ?? undefined, size: q.getAll('size'), fair: q.get('fair') ?? undefined, profit: q.get('profit') ?? undefined });
const page = <T, R>(r: MockRequest, list: T[], row: (x: T) => R) => { const at = Number(r.query.get('page') ?? 1); const pageSize = Math.min(50, Number(r.query.get('pageSize') ?? 30)); return { items: list.slice((at - 1) * pageSize, at * pageSize).map(row), page: at, pageSize, totalItems: list.length }; };
const chart = (r: MockRequest, key: string) => { const c = chartOf(key, (r.query.get('range') ?? 'year') as ChartRange); if (!c) throw missing(r); return c; };
/** The server keeps it as riskFree.net; it is not the line for expensive debt. */
const SAFE_RATE = 20;
const riskFree = toModelRate(SAFE_RATE / 100);
const refusedOf = (tickers: string[], r: MockRequest): RefusedStockDto[] => tickers.filter((x) => !riskOf(x)).map((x) => ({ ticker: x, name: stockOf(x)?.name[r.lang] ?? x, reason: refusalOf(x) }));
const round2 = (v: number) => Math.round(v * 100) / 100;
let last = 90_000;

export const marketRoutes: MockRoutes = {
  'GET /market/stocks': (r) => { const sort = (r.query.get('sort') ?? 'name') as StockSort; return page(r, listStocks(filterOf(r), sort, r.lang), (s) => stockRow(s, r.lang, sort)); },
  'GET /market/stocks/facets': (r) => facetsOf(filterOf(r), r.lang),
  'GET /market/stocks/:ticker': (r) => { const s = stock(r); return { ...stockDetail(s, r.lang), ...(r.signedIn ? { isFavourite: r.state.favourites.some((f) => f.kind === 'stock' && f.code === s.ticker), isPicked: r.state.picks.includes(s.ticker) } : {}) }; },
  'GET /market/stocks/:ticker/chart': (r) => { const { ticker } = stock(r); const c = chart(r, `s:${ticker}`); return { ...c, events: eventsOf(ticker, c.t[0] ?? '', c.t[c.t.length - 1] ?? '') }; },
  'GET /market/stocks/:ticker/shariah': (r) => shariahOf(stock(r), r.lang),
  'GET /market/stocks/:ticker/sector-medians': (r) => mediansOf(stock(r), r.lang),
  'GET /market/indices': (r) => indices.map((i) => ({ code: i.code, name: i.name[r.lang], value: i.value, changePct: i.change, stocks: i.count, chartRanges: rangesOf(`i:${i.code}`, []) })),
  'GET /market/indices/:code/chart': (r) => chart(r, `i:${r.params[0] ?? ''}`),
  'GET /market/sectors': (r) => sectorRows(r.lang),
  'GET /market/map': (r) => mapOf(r.query.get('of') ?? 'indices', r.lang),
  'GET /market/gold': () => goldNow(),
  'GET /market/gold/chart': (r) => { const c = goldChart((r.query.get('range') ?? 'month') as ChartRange); if (!c) throw missing(r); return c; },
  'GET /market/funds/categories': (r) => fundCategories(r.lang),
  'GET /market/funds': (r) => { const sort = (r.query.get('sort') ?? 'returnYtd') as FundSort; const sh = r.query.get('shariah'); const list = fundsIn(r.query.get('category') ?? undefined).filter((f) => (sh === null || f.shariah === (sh === 'true')) && fundMatches(f, r.query.get('q') ?? '')); return page(r, sortFunds(list, sort, r.lang), (f) => fundRow(f, r.lang, sort)); },
  'GET /market/funds/:code': (r) => { const f = fund(r); return { ...fundDetail(f, r.lang), ...(r.signedIn ? { isFavourite: r.state.favourites.some((x) => x.kind === 'fund' && x.code === f.code) } : {}) }; },
  'GET /market/funds/:code/chart': (r) => chart(r, `f:${fund(r).code}`),
  'GET /market/funds/:code/about': (r) => { const f = fund(r); return { ...aboutFund(f.code, r.lang), similar: sortFunds(fundsIn(f.category).filter((x) => x !== f && x.shariah === f.shariah), 'returnYtd', r.lang).slice(0, 5).map((x) => fundPick(x, r.lang)) }; },
  'GET /market/search': (r) => {
    const q = r.query.get('q') ?? '';
    const lead = <T>(list: T[], code: (x: T) => string) => { const rank = (x: T) => { const c = code(x).toLowerCase(); return c === q.toLowerCase() ? 0 : c.startsWith(q.toLowerCase()) ? 1 : 2; }; return [...list].sort((a, b) => rank(a) - rank(b)); };
    const s = lead(listStocks({ q, sectorId: [], size: [] }, 'name', r.lang), (x) => x.ticker);
    const f = lead(sortFunds(fundsIn().filter((x) => fundMatches(x, q)), 'name', r.lang), (x) => x.code);
    return { stocks: s.slice(0, 5).map((x) => stockRow(x, r.lang)), stocksTotal: s.length, funds: f.slice(0, 5).map((x) => fundRow(x, r.lang)), fundsTotal: f.length };
  },
  'POST /market/purification': (r) => { const b = r.body as PurificationBody; const rate = b.method === 'aaoifi' ? undefined : stockOf(b.ticker)?.income; return { ...purification({ ...b, rate }), rate }; },
  'GET /portfolio/picks': (r) => ({ tickers: r.state.picks }),
  'PUT /portfolio/picks': (r) => { r.state.picks = (r.body as { tickers: string[] }).tickers; return { tickers: r.state.picks }; },
  'POST /portfolio/rank': (r) => {
    const { tickers } = r.body as RankBody;
    const known = tickers.map(riskOf).filter((x): x is StockRisk => x !== undefined);
    const rows = rankStocks({ stocks: known, riskFree }).map(({ ticker, reward, marketPlace }) => { const s = known.find((x) => x.ticker === ticker); const stock = stockOf(ticker); return { ticker, name: stock?.name[r.lang] ?? ticker, logo: stock?.logo, expectedReturn: round2((s?.expectedReturn ?? 0) * 100), volatility: round2((s?.volatility ?? 0) * 100), beta: round2(s?.beta ?? 0), reward: round2(reward), marketPlace }; });
    return { rows, refused: refusedOf(tickers, r), safeRate: SAFE_RATE };
  },
  'POST /portfolio/optimize': (r) => {
    const { tickers, amount, capPercent } = r.body as OptimizeBody;
    const known = tickers.map(riskOf).filter((x): x is StockRisk => x !== undefined);
    const input = { stocks: known, marketVariance, riskFree, amount, capPercent, correlation: marketCorrelation };
    const [single, together] = [optimizePortfolio(input), optimizePortfolio({ ...input, model: 'constantCorrelation' })];
    if (!single || !together) throw new MockError(422, { ar: 'اختار سهمين على الأقل ليهم تاريخ أسعار كفاية.', en: 'Pick at least two stocks with enough price history.' }, r.lang, 'needTwo');
    const named = (split: typeof single) => ({ ...split, rows: split.rows.map((x) => ({ ...x, name: stockOf(x.ticker)?.name[r.lang] ?? x.ticker })) });
    const refused = refusedOf(tickers, r);
    return { ...named(single), correlated: named(together), refused, skipped: refused.map((x) => x.ticker), safeRate: SAFE_RATE };
  },
  'GET /favourites': (r) => r.state.favourites.map(({ kind, code }) => { const s = kind === 'stock' ? stockOf(code) : undefined; const f = kind === 'fund' ? fundOf(code) : undefined; return { kind, code, name: s?.name[r.lang] ?? f?.name[r.lang] ?? code, logo: s?.logo ?? f?.logo, price: s?.price ?? f?.price, changePct: s?.change ?? f?.change }; }),
  'GET /favourites/dividends': (r) => r.state.favourites.flatMap(({ kind, code }) => { const x = kind === 'stock' ? comingOf(code) : undefined; return x ? [{ code, name: stockOf(code)?.name[r.lang] ?? code, ...x }] : []; }),
  'POST /favourites': (r) => { const b = r.body as { kind: FavouriteKind; code: string }; if (!r.state.favourites.some((f) => f.kind === b.kind && f.code === b.code)) r.state.favourites.push(b); },
  'DELETE /favourites/:kind/:code': (r) => { r.state.favourites = r.state.favourites.filter((f) => !(f.kind === r.params[0] && f.code === r.params[1])); },
  'GET /alerts': (r) => r.state.alerts,
  'POST /alerts': (r) => { const b = r.body as Omit<AlertDto, 'id' | 'name' | 'isOn'>; const made: AlertDto = { ...b, id: ++last, isOn: true, name: stockOf(b.code)?.name[r.lang] ?? fundOf(b.code)?.name[r.lang] ?? b.code }; r.state.alerts.push(made); return { id: made.id }; },
  'PUT /alerts/:id': (r) => { r.state.alerts = r.state.alerts.map((a) => (a.id === Number(r.params[0]) ? { ...a, ...(r.body as { isOn: boolean }) } : a)); },
  'DELETE /alerts/:id': (r) => { r.state.alerts = r.state.alerts.filter((a) => a.id !== Number(r.params[0])); },
};

