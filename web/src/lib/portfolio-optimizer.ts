export interface PricePoint {
  date: string; // ISO YYYY-MM-DD
  close: number;
}

export interface PriceSeries {
  name: string;
  sector?: string;
  points: PricePoint[];
}

export interface OptimizedAssetRow {
  name: string;
  sector?: string;
  weightPct: number;
  annualReturnPct: number;
  annualVolatilityPct: number;
  beta: number | null;
  sharpe: number;
}

export interface OptimizationResult {
  model: 'SIM' | 'CCM';
  observations: number;
  annualFactor: number;
  portfolioReturnPct: number;
  portfolioVolatilityPct: number;
  portfolioSharpe: number;
  cutOffCStar: number;
  assets: OptimizedAssetRow[];
}

function cleanText(raw: unknown): string {
  if (raw == null) return '';
  return String(raw)
    .replace(/[\u200E\u200F\u202A-\u202E\u2066-\u2069\uFEFF]/g, '')
    .replace(/[٠-٩]/g, (d) => String(d.charCodeAt(0) - 0x0660))
    .trim();
}

function normalizeDateKey(raw: unknown): string | null {
  if (raw == null) return null;
  if (raw instanceof Date && !isNaN(raw.getTime())) {
    return raw.toISOString().slice(0, 10);
  }
  if (typeof raw === 'number' && raw > 20000 && raw < 80000) {
    // Excel serial date
    const utc = new Date(Math.round((raw - 25569) * 86400 * 1000));
    return isNaN(utc.getTime()) ? null : utc.toISOString().slice(0, 10);
  }
  const s = cleanText(raw);
  if (!s) return null;
  const isoMatch = s.match(/^(\d{4})[-/](\d{1,2})[-/](\d{1,2})/);
  if (isoMatch) {
    return `${isoMatch[1]}-${isoMatch[2].padStart(2, '0')}-${isoMatch[3].padStart(2, '0')}`;
  }
  const dmyMatch = s.match(/^(\d{1,2})[-/](\d{1,2})[-/](\d{4})/);
  if (dmyMatch) {
    return `${dmyMatch[3]}-${dmyMatch[2].padStart(2, '0')}-${dmyMatch[1].padStart(2, '0')}`;
  }
  const parsed = new Date(s);
  return isNaN(parsed.getTime()) ? null : parsed.toISOString().slice(0, 10);
}

function parseNumeric(raw: unknown): number | null {
  if (typeof raw === 'number') return Number.isFinite(raw) ? raw : null;
  if (raw == null) return null;
  const cleaned = cleanText(raw).replace(/[,\s]/g, '');
  if (!cleaned) return null;
  const n = Number(cleaned);
  return Number.isFinite(n) ? n : null;
}

export function parsePriceSeriesFromRows(
  name: string,
  rows: Array<Record<string, unknown>>,
  sector?: string
): PriceSeries {
  if (!rows.length) return { name, sector, points: [] };

  const keys = Object.keys(rows[0]);
  const dateKey =
    keys.find((k) => /^(date|تاريخ|التاريخ|time|day)$/i.test(cleanText(k))) ??
    keys.find((k) => /date|تاريخ/i.test(cleanText(k))) ??
    keys[0];

  const closeKey =
    keys.find((k) =>
      /^(close|adj close|adj_close|price|اخر سعر|آخر سعر|سعر الإغلاق|سعر الاغلاق|الإغلاق|الاغلاق|السعر|سعر)$/i.test(
        cleanText(k)
      )
    ) ??
    keys.find((k) => /close|price|اخر سعر|آخر سعر|إغلاق|اغلاق|سعر/i.test(cleanText(k))) ??
    keys[Math.min(1, keys.length - 1)];

  const dedup = new Map<string, number>();
  for (const r of rows) {
    const d = normalizeDateKey(r[dateKey]);
    const c = parseNumeric(r[closeKey]);
    if (d && c != null && c > 0) {
      dedup.set(d, c);
    }
  }

  const points = Array.from(dedup.entries())
    .sort((a, b) => a[0].localeCompare(b[0]))
    .map(([date, close]) => ({ date, close }));

  return { name, sector, points };
}

function inferAnnualFactor(dates: string[]): number {
  if (dates.length < 3) return 252;
  const gaps: number[] = [];
  for (let i = 1; i < Math.min(dates.length, 30); i++) {
    const diffDays = (Date.parse(dates[i]) - Date.parse(dates[i - 1])) / 86400000;
    if (diffDays > 0) gaps.push(diffDays);
  }
  if (!gaps.length) return 252;
  gaps.sort((a, b) => a - b);
  const median = gaps[Math.floor(gaps.length / 2)];
  if (median >= 20) return 12;
  if (median >= 5) return 52;
  return 252;
}

export function alignSeriesReturns(
  seriesList: PriceSeries[]
): { dates: string[]; annualFactor: number; returnsBySeries: number[][] } {
  if (!seriesList.length) return { dates: [], annualFactor: 252, returnsBySeries: [] };

  const maps = seriesList.map((s) => new Map(s.points.map((p) => [p.date, p.close])));
  let commonDates = Array.from(maps[0].keys());
  for (let i = 1; i < maps.length; i++) {
    commonDates = commonDates.filter((d) => maps[i].has(d));
  }
  commonDates.sort((a, b) => a.localeCompare(b));

  if (commonDates.length < 3) {
    throw new Error('عدد التواريخ المشتركة بين الملفات أقل من 3 جلسات.');
  }

  const annualFactor = inferAnnualFactor(commonDates);
  const returnsBySeries = maps.map((m) => {
    const rets: number[] = [];
    for (let i = 1; i < commonDates.length; i++) {
      const prev = m.get(commonDates[i - 1])!;
      const curr = m.get(commonDates[i])!;
      rets.push((curr - prev) / prev);
    }
    return rets;
  });

  return { dates: commonDates.slice(1), annualFactor, returnsBySeries };
}

function mean(arr: number[]): number {
  return arr.reduce((a, b) => a + b, 0) / arr.length;
}

function covariance(a: number[], b: number[]): number {
  const ma = mean(a);
  const mb = mean(b);
  let sum = 0;
  for (let i = 0; i < a.length; i++) {
    sum += (a[i] - ma) * (b[i] - mb);
  }
  return sum / Math.max(1, a.length - 1);
}

/**
 * Elton-Gruber Single Index Model (SIM) — Optimal Portfolio without short sales.
 */
export function optimizeSingleIndexModel(
  stocks: PriceSeries[],
  indexSeries: PriceSeries,
  annualRfPct: number
): OptimizationResult {
  if (stocks.length < 2) throw new Error('أضف سهمين على الأقل لتكوين المحفظة.');
  const { dates, annualFactor, returnsBySeries } = alignSeriesReturns([...stocks, indexSeries]);
  const marketRets = returnsBySeries[returnsBySeries.length - 1];
  const mMean = mean(marketRets) * annualFactor;
  const mVar = Math.max(1e-9, covariance(marketRets, marketRets) * annualFactor);
  const rf = annualRfPct / 100;

  const stats = stocks.map((s, idx) => {
    const r = returnsBySeries[idx];
    const annRet = mean(r) * annualFactor;
    const annVar = Math.max(1e-9, covariance(r, r) * annualFactor);
    const beta = covariance(r, marketRets) * annualFactor / mVar;
    const residualVar = Math.max(1e-6, annVar - beta * beta * mVar);
    const excessOverBeta = beta > 1e-4 ? (annRet - rf) / beta : -Infinity;
    const sharpe = (annRet - rf) / Math.sqrt(annVar);
    return {
      name: s.name,
      sector: s.sector,
      annRet,
      annVol: Math.sqrt(annVar),
      beta,
      residualVar,
      excessOverBeta,
      sharpe,
    };
  });

  const ranked = [...stats]
    .filter((x) => x.beta > 1e-4 && x.annRet > rf)
    .sort((a, b) => b.excessOverBeta - a.excessOverBeta);

  let cutOff = 0;
  let included: typeof ranked = [];

  if (ranked.length > 0) {
    let sumNum = 0;
    let sumDen = 0;
    let bestC = -Infinity;
    let bestIdx = -1;

    for (let i = 0; i < ranked.length; i++) {
      const item = ranked[i];
      sumNum += ((item.annRet - rf) * item.beta) / item.residualVar;
      sumDen += (item.beta * item.beta) / item.residualVar;
      const c = (mVar * sumNum) / (1 + mVar * sumDen);
      if (item.excessOverBeta > c && c > bestC) {
        bestC = c;
        bestIdx = i;
      }
    }
    if (bestIdx >= 0) {
      cutOff = bestC;
      included = ranked.slice(0, bestIdx + 1);
    }
  }

  // Fallback to top Sharpe positive weights if no stock beats Rf
  const rawZ = new Map<string, number>();
  if (included.length > 0) {
    for (const item of included) {
      const z = (item.beta / item.residualVar) * (item.excessOverBeta - cutOff);
      if (z > 0) rawZ.set(item.name, z);
    }
  }
  if (rawZ.size === 0) {
    const best = [...stats].sort((a, b) => b.sharpe - a.sharpe).slice(0, Math.min(3, stats.length));
    best.forEach((b) => rawZ.set(b.name, 1 / best.length));
  }

  const totalZ = Array.from(rawZ.values()).reduce((a, b) => a + b, 0);
  const assets: OptimizedAssetRow[] = stats.map((st) => {
    const w = ((rawZ.get(st.name) ?? 0) / totalZ) * 100;
    return {
      name: st.name,
      sector: st.sector,
      weightPct: Math.round(w * 100) / 100,
      annualReturnPct: Math.round(st.annRet * 10000) / 100,
      annualVolatilityPct: Math.round(st.annVol * 10000) / 100,
      beta: Math.round(st.beta * 100) / 100,
      sharpe: Math.round(st.sharpe * 100) / 100,
    };
  });

  // Portfolio metrics
  const portRet = assets.reduce((acc, a) => acc + (a.weightPct / 100) * (a.annualReturnPct / 100), 0);
  const portBeta = assets.reduce((acc, a) => acc + (a.weightPct / 100) * (a.beta ?? 0), 0);
  const portResVar = stats.reduce((acc, st) => {
    const w = (rawZ.get(st.name) ?? 0) / totalZ;
    return acc + w * w * st.residualVar;
  }, 0);
  const portVol = Math.sqrt(Math.max(1e-9, portBeta * portBeta * mVar + portResVar));
  const portSharpe = (portRet - rf) / portVol;

  return {
    model: 'SIM',
    observations: dates.length,
    annualFactor,
    portfolioReturnPct: Math.round(portRet * 10000) / 100,
    portfolioVolatilityPct: Math.round(portVol * 10000) / 100,
    portfolioSharpe: Math.round(portSharpe * 100) / 100,
    cutOffCStar: Math.round(cutOff * 10000) / 10000,
    assets: assets.sort((a, b) => b.weightPct - a.weightPct),
  };
}

/**
 * Elton-Gruber Constant Correlation Model (CCM) — Optimal Portfolio without short sales.
 */
export function optimizeConstantCorrelationModel(
  stocks: PriceSeries[],
  annualRfPct: number
): OptimizationResult {
  if (stocks.length < 2) throw new Error('أضف سهمين على الأقل لتكوين المحفظة.');
  const { dates, annualFactor, returnsBySeries } = alignSeriesReturns(stocks);
  const rf = annualRfPct / 100;

  const stats = stocks.map((s, idx) => {
    const r = returnsBySeries[idx];
    const annRet = mean(r) * annualFactor;
    const annVol = Math.sqrt(Math.max(1e-9, covariance(r, r) * annualFactor));
    const sharpe = (annRet - rf) / annVol;
    return { name: s.name, sector: s.sector, annRet, annVol, sharpe };
  });

  // Average pairwise correlation rho_bar
  let corrSum = 0;
  let pairs = 0;
  for (let i = 0; i < returnsBySeries.length; i++) {
    for (let j = i + 1; j < returnsBySeries.length; j++) {
      const cov = covariance(returnsBySeries[i], returnsBySeries[j]) * annualFactor;
      const rho = cov / (stats[i].annVol * stats[j].annVol);
      corrSum += Math.max(-0.99, Math.min(0.99, rho));
      pairs++;
    }
  }
  const rhoBar = Math.max(0.01, pairs > 0 ? corrSum / pairs : 0.25);

  const ranked = [...stats].filter((x) => x.annRet > rf).sort((a, b) => b.sharpe - a.sharpe);
  let cutOff = 0;
  let included: typeof ranked = [];

  if (ranked.length > 0) {
    let sumSharpe = 0;
    let bestC = -Infinity;
    let bestIdx = -1;
    for (let i = 0; i < ranked.length; i++) {
      sumSharpe += ranked[i].sharpe;
      const c = (rhoBar / (1 - rhoBar + (i + 1) * rhoBar)) * sumSharpe;
      if (ranked[i].sharpe > c && c > bestC) {
        bestC = c;
        bestIdx = i;
      }
    }
    if (bestIdx >= 0) {
      cutOff = bestC;
      included = ranked.slice(0, bestIdx + 1);
    }
  }

  const rawZ = new Map<string, number>();
  if (included.length > 0) {
    for (const item of included) {
      const z = (1 / ((1 - rhoBar) * item.annVol)) * (item.sharpe - cutOff);
      if (z > 0) rawZ.set(item.name, z);
    }
  }
  if (rawZ.size === 0) {
    const best = [...stats].sort((a, b) => b.sharpe - a.sharpe).slice(0, Math.min(3, stats.length));
    best.forEach((b) => rawZ.set(b.name, 1 / best.length));
  }

  const totalZ = Array.from(rawZ.values()).reduce((a, b) => a + b, 0);
  const assets: OptimizedAssetRow[] = stats.map((st) => ({
    name: st.name,
    sector: st.sector,
    weightPct: Math.round(((rawZ.get(st.name) ?? 0) / totalZ) * 10000) / 100,
    annualReturnPct: Math.round(st.annRet * 10000) / 100,
    annualVolatilityPct: Math.round(st.annVol * 10000) / 100,
    beta: null,
    sharpe: Math.round(st.sharpe * 100) / 100,
  }));

  const portRet = assets.reduce((acc, a) => acc + (a.weightPct / 100) * (a.annualReturnPct / 100), 0);
  let portVar = 0;
  for (let i = 0; i < stats.length; i++) {
    for (let j = 0; j < stats.length; j++) {
      const wi = (rawZ.get(stats[i].name) ?? 0) / totalZ;
      const wj = (rawZ.get(stats[j].name) ?? 0) / totalZ;
      const cov = covariance(returnsBySeries[i], returnsBySeries[j]) * annualFactor;
      portVar += wi * wj * cov;
    }
  }
  const portVol = Math.sqrt(Math.max(1e-9, portVar));
  const portSharpe = (portRet - rf) / portVol;

  return {
    model: 'CCM',
    observations: dates.length,
    annualFactor,
    portfolioReturnPct: Math.round(portRet * 10000) / 100,
    portfolioVolatilityPct: Math.round(portVol * 10000) / 100,
    portfolioSharpe: Math.round(portSharpe * 100) / 100,
    cutOffCStar: Math.round(cutOff * 10000) / 10000,
    assets: assets.sort((a, b) => b.weightPct - a.weightPct),
  };
}

/**
 * Picks the highest Sharpe-ratio champion from each sector, then optimizes across champions.
 */
export function pickSectorChampions(
  stocks: PriceSeries[],
  annualRfPct: number
): PriceSeries[] {
  const bySector = new Map<string, PriceSeries[]>();
  for (const s of stocks) {
    const key = (s.sector || 'عام').trim();
    const list = bySector.get(key) ?? [];
    list.push(s);
    bySector.set(key, list);
  }

  const rf = annualRfPct / 100;
  const champions: PriceSeries[] = [];

  for (const [, group] of bySector.entries()) {
    if (group.length === 1) {
      champions.push(group[0]);
      continue;
    }
    const { annualFactor, returnsBySeries } = alignSeriesReturns(group);
    let bestIdx = 0;
    let bestSharpe = -Infinity;
    group.forEach((_, idx) => {
      const r = returnsBySeries[idx];
      const annRet = mean(r) * annualFactor;
      const annVol = Math.sqrt(Math.max(1e-9, covariance(r, r) * annualFactor));
      const sharpe = (annRet - rf) / annVol;
      if (sharpe > bestSharpe) {
        bestSharpe = sharpe;
        bestIdx = idx;
      }
    });
    champions.push(group[bestIdx]);
  }

  return champions;
}

/**
 * Builds a valid 100%-allocated result when sector-champion selection yields a single asset
 * (e.g., all chosen stocks belong to the same sector).
 */
export function buildSingleChampionResult(
  champion: PriceSeries,
  indexSeries: PriceSeries | null,
  annualRfPct: number,
  model: 'SIM' | 'CCM'
): OptimizationResult {
  const rf = annualRfPct / 100;
  const seriesToAlign = model === 'SIM' && indexSeries ? [champion, indexSeries] : [champion];
  const { dates, annualFactor, returnsBySeries } = alignSeriesReturns(seriesToAlign);
  if (dates.length < 3) {
    throw new Error('عدد الجلسات المشتركة أقل من 3 جلسات.');
  }

  const r = returnsBySeries[0];
  const annRet = mean(r) * annualFactor;
  const annVol = Math.sqrt(Math.max(1e-9, covariance(r, r) * annualFactor));
  const sharpe = (annRet - rf) / annVol;

  let beta: number | null = null;
  if (model === 'SIM' && returnsBySeries.length > 1) {
    const rIdx = returnsBySeries[1];
    const varIdx = Math.max(1e-9, covariance(rIdx, rIdx));
    beta = Math.round((covariance(r, rIdx) / varIdx) * 100) / 100;
  }

  const annualReturnPct = Math.round(annRet * 10000) / 100;
  const annualVolatilityPct = Math.round(annVol * 10000) / 100;
  const sharpeRounded = Math.round(sharpe * 100) / 100;

  return {
    model,
    observations: dates.length,
    annualFactor,
    portfolioReturnPct: annualReturnPct,
    portfolioVolatilityPct: annualVolatilityPct,
    portfolioSharpe: sharpeRounded,
    cutOffCStar: 0,
    assets: [
      {
        name: champion.name,
        sector: champion.sector,
        weightPct: 100,
        annualReturnPct,
        annualVolatilityPct,
        beta,
        sharpe: sharpeRounded,
      },
    ],
  };
}
