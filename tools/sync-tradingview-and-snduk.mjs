import fs from 'node:fs';
import path from 'node:path';

const ROOT = process.cwd();
const LOGOS_DIR = path.join(ROOT, 'web', 'public', 'logos', 'stocks');
const DATA_DIR = path.join(ROOT, 'web', 'public', 'data');

fs.mkdirSync(LOGOS_DIR, { recursive: true });
fs.mkdirSync(DATA_DIR, { recursive: true });

async function fetchJson(url, options) {
  const res = await fetch(url, options);
  if (!res.ok) {
    throw new Error(`HTTP ${res.status} for ${url}`);
  }
  return res.json();
}

async function downloadLogo(ticker, logoid) {
  if (!logoid) return false;
  const outPath = path.join(LOGOS_DIR, `${ticker.toUpperCase()}.svg`);
  if (fs.existsSync(outPath) && fs.statSync(outPath).size > 0) {
    return true;
  }
  const candidates = [
    `https://s3-symbol-logo.tradingview.com/${logoid}--big.svg`,
    `https://s3-symbol-logo.tradingview.com/${logoid}.svg`,
  ];
  for (const url of candidates) {
    try {
      const res = await fetch(url, {
        headers: { 'User-Agent': 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36' },
      });
      if (!res.ok) continue;
      const svg = await res.text();
      if (svg.includes('<svg')) {
        fs.writeFileSync(outPath, svg, 'utf8');
        return true;
      }
    } catch {
      // try next candidate
    }
  }
  return false;
}

function computeClassicPivot(high, low, close) {
  if (
    typeof high !== 'number' ||
    typeof low !== 'number' ||
    typeof close !== 'number' ||
    !Number.isFinite(high) ||
    !Number.isFinite(low) ||
    !Number.isFinite(close) ||
    high <= 0 ||
    low <= 0 ||
    close <= 0 ||
    high < low
  ) {
    return null;
  }
  const pivot = (high + low + close) / 3;
  const r1 = 2 * pivot - low;
  const s1 = Math.max(0.01, 2 * pivot - high);
  const r2 = pivot + (high - low);
  const s2 = Math.max(0.01, pivot - (high - low));
  return {
    pivot: Number(pivot.toFixed(2)),
    s1: Number(s1.toFixed(2)),
    s2: Number(s2.toFixed(2)),
    r1: Number(r1.toFixed(2)),
    r2: Number(r2.toFixed(2)),
  };
}

async function run() {
  // 1. Fetch all EGX stocks from TradingView
  const tvStocksResp = await fetchJson('https://scanner.tradingview.com/egypt/scan', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', 'User-Agent': 'Mozilla/5.0' },
    body: JSON.stringify({
      filter: [{ left: 'exchange', operation: 'equal', right: 'EGX' }],
      options: { lang: 'en' },
      columns: [
        'name',
        'description',
        'open',
        'high',
        'low',
        'close',
        'change',
        'market_cap_basic',
        'currency',
        'logoid',
        'price_earnings_ttm',
        'price_book_fq',
      ],
      range: [0, 350],
    }),
  });

  const rows = tvStocksResp.data || [];
  const logoTasks = [];
  const stocks = {};

  for (const row of rows) {
    const [ticker, , open, high, low, close, change, marketCap, currency, logoid, pe, pb] = row.d || [];
    if (!ticker) continue;
    const key = String(ticker).toUpperCase();
    const sr = computeClassicPivot(high, low, close);
    stocks[key] = {
      open: typeof open === 'number' ? Number(open.toFixed(4)) : null,
      high: typeof high === 'number' ? Number(high.toFixed(4)) : null,
      low: typeof low === 'number' ? Number(low.toFixed(4)) : null,
      price: typeof close === 'number' ? Number(close.toFixed(4)) : null,
      changePct: typeof change === 'number' ? Number(change.toFixed(2)) : null,
      marketCap: typeof marketCap === 'number' && marketCap > 0 ? Math.round(marketCap) : null,
      pe: typeof pe === 'number' && Number.isFinite(pe) ? Number(pe.toFixed(2)) : null,
      pb: typeof pb === 'number' && Number.isFinite(pb) ? Number(pb.toFixed(2)) : null,
      pivot: sr?.pivot ?? null,
      s1: sr?.s1 ?? null,
      s2: sr?.s2 ?? null,
      r1: sr?.r1 ?? null,
      r2: sr?.r2 ?? null,
      currency: currency || 'EGP',
      hasLogo: Boolean(logoid),
    };
    if (logoid) {
      logoTasks.push({ ticker: key, logoid: String(logoid) });
    }
  }

  // Download SVG logos in batches of 20
  let logosDownloaded = 0;
  const batchSize = 20;
  for (let i = 0; i < logoTasks.length; i += batchSize) {
    const batch = logoTasks.slice(i, i + batchSize);
    const results = await Promise.all(
      batch.map(async (item) => {
        const ok = await downloadLogo(item.ticker, item.logoid);
        if (!ok) stocks[item.ticker].hasLogo = false;
        return ok;
      })
    );
    logosDownloaded += results.filter(Boolean).length;
  }

  // 2. Fetch EGX Indices from TradingView
  const tvIndicesResp = await fetchJson('https://scanner.tradingview.com/egypt/scan', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json', 'User-Agent': 'Mozilla/5.0' },
    body: JSON.stringify({
      symbols: {
        tickers: ['EGX:EGX30', 'EGX:EGX70EWI', 'EGX:EGX100EWI', 'EGX:TAMAYUZ'],
      },
      columns: ['name', 'close', 'change'],
    }),
  });

  const indexKeyMap = {
    EGX30: 'EGX30',
    EGX70EWI: 'EGX70',
    EGX100EWI: 'EGX100',
    TAMAYUZ: 'TAMAYUZ',
  };
  const indices = {};
  for (const row of tvIndicesResp.data || []) {
    const [name, close, change] = row.d || [];
    const mapped = indexKeyMap[String(name).toUpperCase()];
    if (!mapped) continue;
    indices[mapped] = {
      value: typeof close === 'number' ? Number(close.toFixed(2)) : null,
      changePct: typeof change === 'number' ? Number(change.toFixed(2)) : null,
    };
  }

  const tvOut = {
    updatedAt: new Date().toISOString(),
    stocksCount: Object.keys(stocks).length,
    logosCount: logosDownloaded,
    stocks,
    indices,
  };
  fs.writeFileSync(path.join(DATA_DIR, 'tv-live-quotes.json'), JSON.stringify(tvOut));

  // 3. Fetch live EGX funds from Snduk
  const sndukInput = {
    '0': {
      json: {
        type: null,
        country: 'EG',
        search: null,
        minInvestment: 0,
        maxInvestment: 1000000,
        minPerformance: 0,
        maxPerformance: 100,
        isIslamic: null,
        categoryId: null,
        sortBy: 'performance',
        sortDirection: 'desc',
        isActive: true,
        limit: 1000,
        offset: 0,
      },
      meta: {
        values: {
          type: ['undefined'],
          search: ['undefined'],
          isIslamic: ['undefined'],
          categoryId: ['undefined'],
        },
        v: 1,
      },
    },
  };
  const sndukUrl =
    'https://snduk.com/api/trpc/funds.list?batch=1&input=' +
    encodeURIComponent(JSON.stringify(sndukInput));
  const sndukResp = await fetchJson(sndukUrl, {
    headers: {
      'User-Agent': 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36',
      Referer: 'https://snduk.com/eg/funds?lang=ar',
    },
  });
  const sndukList = sndukResp?.[0]?.result?.data?.json?.funds || [];
  const funds = {};
  let fundsWithDaily = 0;
  for (const f of sndukList) {
    const slug = f.customSlug || f.slug;
    if (!slug) continue;
    const dailyChange =
      typeof f.dailyChange === 'number' && Number.isFinite(f.dailyChange)
        ? Number(f.dailyChange.toFixed(2))
        : null;
    if (dailyChange != null) fundsWithDaily++;
    const currentPrice =
      typeof f.currentPrice === 'number' && Number.isFinite(f.currentPrice)
        ? Number(f.currentPrice.toFixed(4))
        : null;
    const ret1y =
      typeof f.returns?.['1Y'] === 'number' && Number.isFinite(f.returns['1Y'])
        ? Number(f.returns['1Y'].toFixed(2))
        : null;
    funds[slug] = {
      currentPrice,
      dailyChange,
      return1Y: ret1y,
    };
  }

  const sndukOut = {
    updatedAt: new Date().toISOString(),
    count: Object.keys(funds).length,
    fundsWithDaily,
    funds,
  };
  fs.writeFileSync(path.join(DATA_DIR, 'snduk-live-funds.json'), JSON.stringify(sndukOut));

  console.log(
    JSON.stringify({
      tvStocks: tvOut.stocksCount,
      logosDownloaded: tvOut.logosCount,
      tvIndices: Object.keys(indices).length,
      sndukFunds: sndukOut.count,
      sndukWithDailyChange: sndukOut.fundsWithDaily,
    })
  );
}

run().catch((err) => {
  console.error(err);
  process.exit(1);
});
