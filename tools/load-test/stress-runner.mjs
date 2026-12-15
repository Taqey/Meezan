import fs from 'node:fs/promises';
import os from 'node:os';
import path from 'node:path';
import { monitorEventLoopDelay } from 'node:perf_hooks';
import autocannon from 'autocannon';

const TARGET_URL = (process.env.TARGET_URL || 'https://meezaan.runasp.net').replace(/\/+$/, '');
const LOAD_TEST_SECRET = process.env.LOAD_TEST_SECRET || '';
const WARMUP_SECONDS = Number(process.env.WARMUP_SECONDS || 30);
const STAGE_SECONDS = Number(process.env.STAGE_SECONDS || 60);
const COOLDOWN_SECONDS = Number(process.env.COOLDOWN_SECONDS || 10);
const MAX_CONCURRENT = Number(process.env.MAX_CONCURRENT || 2000);
const OUTPUT_PATH = process.env.OUTPUT_PATH || path.resolve(process.cwd(), 'stress-report.md');

const ENDPOINTS = [
  '/api/stocks?page=1&pageSize=20',
  '/api/funds?page=1&pageSize=20',
  '/api/indices',
  '/api/market-snapshots',
];

const RAMP_LEVELS = [10, 35, 60, 85, 110, 165, 250, 375, 560, 840, 1260, 2000].filter(
  (c) => c <= MAX_CONCURRENT
);

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

function buildHeaders() {
  const headers = { Accept: 'application/json' };
  if (LOAD_TEST_SECRET) {
    headers['X-Load-Test'] = LOAD_TEST_SECRET;
  }
  return headers;
}

async function runStage({ title, connections, duration, urls }) {
  const requests = urls.map((p) => ({ method: 'GET', path: p }));
  const headers = buildHeaders();

  const elMonitor = monitorEventLoopDelay({ resolution: 20 });
  elMonitor.enable();
  const cpuStart = process.cpuUsage();
  const wallStart = Date.now();
  const cpuCores = Math.max(1, os.cpus().length);

  const res = await autocannon({
    url: TARGET_URL,
    connections,
    duration,
    pipelining: 1,
    timeout: 15,
    requests,
    headers,
  });

  const wallMs = Math.max(1, Date.now() - wallStart);
  const cpuDelta = process.cpuUsage(cpuStart);
  elMonitor.disable();

  const clientCpuPct = Math.round(((cpuDelta.user + cpuDelta.system) / 1000 / (wallMs * cpuCores)) * 1000) / 10;
  const elLagP95Ms = Math.round((elMonitor.percentile(95) / 1e6) * 10) / 10;
  const clientSaturated = clientCpuPct > 85 || elLagP95Ms > 50;

  const totalReqs = res.requests.total || 0;
  const count2xx = res['2xx'] || 0;
  const count429 = res.statusCodeStats?.['429']?.count || 0;
  const count5xx = res['5xx'] || 0;
  const timeouts = res.timeouts || 0;
  const connErrors = res.errors || 0;
  const non2xxErrors = count5xx + timeouts + connErrors;

  const actualDurationSec = Math.round((res.duration || duration) * 10) / 10;
  const rps2xx = Math.round((count2xx / Math.max(0.1, actualDurationSec)) * 10) / 10;
  const errorPct = totalReqs > 0 ? Math.round((non2xxErrors / totalReqs) * 1000) / 10 : 100;

  return {
    title,
    concurrency: connections,
    totalReqs,
    durationSec: actualDurationSec,
    rps2xx,
    min: Math.round(res.latency.min || 0),
    p50: Math.round(res.latency.p50 || 0),
    p95: Math.round(res.latency.p97_5 || res.latency.p90 || 0),
    p99: Math.round(res.latency.p99 || 0),
    max: Math.round(res.latency.max || 0),
    count2xx,
    count429,
    count5xx,
    timeouts,
    connErrors,
    errorPct,
    clientCpuPct,
    elLagP95Ms,
    clientSaturated,
  };
}

function checkStopCondition(stage, prevStages) {
  if (stage.count429 > 0) {
    return 'HOSTING_429_DETECTED (429 returned despite X-Load-Test bypass — hosting layer is throttling requests)';
  }
  if (stage.count2xx === 0) {
    return 'SERVER_UNRESPONSIVE (0 successful 2xx responses)';
  }
  if (stage.p95 > 2000) {
    return `LATENCY_SLA_BREACHED (p95 ${stage.p95}ms > 2000ms)`;
  }
  if (stage.errorPct > 5) {
    return `ERROR_RATE_BREACHED (${stage.errorPct}% > 5%)`;
  }
  if (prevStages.length >= 2) {
    const p1 = prevStages[prevStages.length - 1];
    const p2 = prevStages[prevStages.length - 2];
    if (stage.rps2xx < p1.rps2xx && p1.rps2xx < p2.rps2xx) {
      return `THROUGHPUT_DEGRADATION (2 consecutive drops: ${p2.rps2xx} -> ${p1.rps2xx} -> ${stage.rps2xx} req/s)`;
    }
  }
  return null;
}

function formatTable(rows) {
  const header =
    '| Concurrency | Total Reqs | Duration | 2xx req/s | min | p50 | p95 | p99 | max | Error % | Statuses (2xx / 429 / 5xx / timeout / err) | Client CPU / EL Lag |';
  const sep = '| :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- | :---: |';
  const lines = rows.map(
    (r) =>
      `| ${r.concurrency} | ${r.totalReqs} | ${r.durationSec}s | **${r.rps2xx}** | ${r.min}ms | ${r.p50}ms | **${r.p95}ms** | ${r.p99}ms | ${r.max}ms | ${r.errorPct}% | 2xx:${r.count2xx} / 429:${r.count429} / 5xx:${r.count5xx} / to:${r.timeouts} / err:${r.connErrors} | ${r.clientCpuPct}% / ${r.elLagP95Ms}ms${r.clientSaturated ? ' (SATURATED)' : ''} |`
  );
  return [header, sep, ...lines].join('\n');
}

function buildMermaidCharts(rows) {
  const xs = rows.map((r) => `"${r.concurrency}"`).join(', ');
  const rpsVals = rows.map((r) => r.rps2xx).join(', ');
  const p95Vals = rows.map((r) => r.p95).join(', ');

  return `
\`\`\`mermaid
xychart-beta
    title "Concurrency vs Successful Throughput (2xx req/s)"
    x-axis "Concurrency" [${xs}]
    y-axis "2xx req/s" 0 --> ${Math.max(50, ...rows.map((r) => Math.ceil(r.rps2xx * 1.15)))}
    line [${rpsVals}]
\`\`\`

\`\`\`mermaid
xychart-beta
    title "Concurrency vs p95 Latency (ms)"
    x-axis "Concurrency" [${xs}]
    y-axis "p95 Latency (ms)" 0 --> ${Math.max(2200, ...rows.map((r) => Math.ceil(r.p95 * 1.15)))}
    line [${p95Vals}]
\`\`\`
`;
}

async function main() {
  console.log(`Target: ${TARGET_URL}`);
  console.log(`X-Load-Test Header: ${LOAD_TEST_SECRET ? 'ENABLED' : 'DISABLED (per-IP rate limit will apply)'}`);

  // 1. Warmup (ignored)
  console.log(`\n[Warmup] 5 concurrent for ${WARMUP_SECONDS}s (discarded)...`);
  await runStage({ title: 'Warmup', connections: 5, duration: WARMUP_SECONDS, urls: ENDPOINTS });
  await sleep(COOLDOWN_SECONDS * 1000);

  // 2. Stepped Stress Ramp
  const stages = [];
  let breakingStage = null;
  let stopReason = null;

  for (const c of RAMP_LEVELS) {
    console.log(`\n[Stress] Concurrency=${c} for ${STAGE_SECONDS}s...`);
    const stage = await runStage({ title: `Ramp ${c}`, connections: c, duration: STAGE_SECONDS, urls: ENDPOINTS });
    stages.push(stage);
    console.log(
      `  -> 2xx=${stage.rps2xx} req/s | p95=${stage.p95}ms | err=${stage.errorPct}% | 429=${stage.count429} | clientCPU=${stage.clientCpuPct}%`
    );

    const reason = checkStopCondition(stage, stages.slice(0, -1));
    if (reason) {
      breakingStage = stage;
      stopReason = reason;
      console.log(`  [STOP CONDITION MET]: ${reason}`);
      break;
    }

    if (c < RAMP_LEVELS[RAMP_LEVELS.length - 1]) {
      await sleep(COOLDOWN_SECONDS * 1000);
    }
  }

  const lastSafeStage =
    breakingStage && stages.length >= 2
      ? stages[stages.length - 2]
      : !breakingStage
        ? stages[stages.length - 1]
        : null;

  // 3. Recovery Confirmation
  let recoveryStage = null;
  if (lastSafeStage) {
    console.log(`\n[Recovery] Cooling ${COOLDOWN_SECONDS}s then re-testing safe level=${lastSafeStage.concurrency} for ${STAGE_SECONDS}s...`);
    await sleep(COOLDOWN_SECONDS * 1000);
    recoveryStage = await runStage({
      title: 'Recovery Confirmation',
      connections: lastSafeStage.concurrency,
      duration: STAGE_SECONDS,
      urls: ENDPOINTS,
    });
  }

  // 4. Per-Endpoint Isolation at Safe Concurrency
  const isolationConcurrency = lastSafeStage ? lastSafeStage.concurrency : 10;
  const endpointRows = [];
  for (const ep of ENDPOINTS) {
    console.log(`\n[Isolation] ${ep} at concurrency=${isolationConcurrency} for ${STAGE_SECONDS}s...`);
    await sleep(COOLDOWN_SECONDS * 1000);
    const r = await runStage({
      title: ep,
      connections: isolationConcurrency,
      duration: STAGE_SECONDS,
      urls: [ep],
    });
    endpointRows.push({ endpoint: ep, ...r });
  }

  const maxThroughputStage = stages.reduce((best, cur) => (cur.rps2xx > best.rps2xx ? cur : best), stages[0]);
  const clientWarn = stages.some((s) => s.clientSaturated);

  const md = `# Backend Scientific Stress Test Report

- **Target:** \`${TARGET_URL}\`
- **Date:** ${new Date().toISOString()}
- **Client Host:** ${os.hostname()} (${os.platform()} / ${os.cpus().length} vCPU)
- **X-Load-Test Bypass:** ${LOAD_TEST_SECRET ? 'Configured' : 'Not Configured'}

## 1. Combined 4-Endpoint Stress Ramp Results

${formatTable(stages)}

${buildMermaidCharts(stages)}

## 2. Recovery Confirmation (${lastSafeStage ? `${lastSafeStage.concurrency} concurrent` : 'N/A'})

${recoveryStage ? formatTable([recoveryStage]) : '_No safe stage recorded before breaking point._'}

## 3. Per-Endpoint Bottleneck Isolation (Concurrency = ${isolationConcurrency})

| Endpoint | 2xx req/s | p50 | p95 | p99 | max | Error % |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: |
${endpointRows
  .map((r) => `| \`${r.endpoint}\` | **${r.rps2xx}** | ${r.p50}ms | **${r.p95}ms** | ${r.p99}ms | ${r.max}ms | ${r.errorPct}% |`)
  .join('\n')}

## 4. Scientific Summary
- **Max Safe Concurrency:** ${lastSafeStage ? `${lastSafeStage.concurrency} concurrent` : 'Below initial level (10)'}
- **Max Sustained 2xx Throughput:** ${maxThroughputStage ? `${maxThroughputStage.rps2xx} req/s (at ${maxThroughputStage.concurrency} concurrent)` : 'N/A'}
- **Breaking Point:** ${breakingStage ? `${breakingStage.concurrency} concurrent — ${stopReason}` : `Not reached up to ${MAX_CONCURRENT} concurrent`}
- **Client Integrity:** ${clientWarn ? 'WARNING: Client CPU > 85% or event-loop lag > 50ms detected during at least one stage.' : 'CLEAN: Client CPU and event-loop remained healthy across all stages.'}
`;

  await fs.writeFile(OUTPUT_PATH, md, 'utf8');
  console.log(`\nReport written to ${OUTPUT_PATH}`);
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
