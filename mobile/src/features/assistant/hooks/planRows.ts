import type { Bucket } from '@meezan/core/contracts/assistant/Bucket';
import type { InvestmentPlanDto } from '@meezan/core/contracts/assistant/InvestmentPlanDto';
import type { Palette } from '@/lib/theme/palette';

export type PlanBucket = Bucket | 'stocks';

export const bucketColor: Record<PlanBucket, keyof Palette> = { core: 'pie1', sat: 'pie4', balanced: 'pie6', fi: 'pie2', capital_preservation: 'pie5', gold: 'pie3', stocks: 'pie1' };

export interface PlanRow {
  bucket: PlanBucket;
  percent: number;
  owned: number;
}

/** With own stocks, the two stock buckets become one line and the rest stays in funds. */
export function planRows(plan: InvestmentPlanDto, stocks: boolean): PlanRow[] {
  const rows = plan.allocations.map((a): PlanRow => ({ bucket: a.bucket, percent: a.percent, owned: a.owned ?? 0 }));
  if (!stocks) return rows;
  const equity = rows.filter((r) => r.bucket === 'core' || r.bucket === 'sat');
  return [{ bucket: 'stocks', percent: Math.round(equity.reduce((sum, r) => sum + r.percent, 0) * 10) / 10, owned: equity.reduce((sum, r) => sum + r.owned, 0) }, ...rows.filter((r) => !equity.includes(r))];
}

/** What is owned beside its target, and the class that is at least 10 points behind. */
export function planDrift(rows: readonly PlanRow[]) {
  const total = rows.reduce((sum, r) => sum + r.owned, 0);
  if (!total) return null;
  const list = rows.map((r) => ({ bucket: r.bucket, now: Math.round((r.owned / total) * 100), target: r.percent }));
  const behind = list.reduce((a, b) => (b.target - b.now > a.target - a.now ? b : a));
  return { list, behind: behind.target - behind.now >= 10 ? behind.bucket : null };
}
