import type { AllocationBucket, HoldingItem, RebalanceRow } from './types';

export function computeRebalancePlan(targetBuckets: AllocationBucket[], holdings: HoldingItem[], extraMonthlyEgp: number) {
  const totalActual = holdings.reduce((acc, h) => acc + Math.max(0, h.currentValueEgp), 0);
  const byBucket: Record<string, number> = {};
  for (const h of holdings) {
    byBucket[h.bucket] = (byBucket[h.bucket] || 0) + Math.max(0, h.currentValueEgp);
  }

  const rawRows = targetBuckets.map((tb) => {
    const actualEgp = byBucket[tb.key] || 0;
    const actualPct = totalActual > 0 ? Math.round((actualEgp / totalActual) * 1000) / 10 : 0;
    const targetEgp = Math.round((totalActual * tb.pct) / 100);
    const deltaEgp = targetEgp - actualEgp;
    const driftAlert = totalActual > 0 && Math.abs(actualPct - tb.pct) >= 10;
    return {
      bucket: tb.key,
      labelAr: tb.labelAr,
      targetPct: tb.pct,
      actualPct,
      actualEgp,
      deltaEgp,
      driftAlert,
      underweight: Math.max(0, deltaEgp),
    };
  });

  const totalUnderweight = rawRows.reduce((a, r) => a + r.underweight, 0);
  const rows: RebalanceRow[] = rawRows.map((r) => {
    const suggestedNewContributionEgp =
      extraMonthlyEgp <= 0
        ? 0
        : totalUnderweight > 0
          ? Math.round((r.underweight / totalUnderweight) * extraMonthlyEgp)
          : Math.round((r.targetPct / 100) * extraMonthlyEgp);

    return {
      bucket: r.bucket,
      labelAr: r.labelAr,
      targetPct: r.targetPct,
      actualPct: r.actualPct,
      actualEgp: r.actualEgp,
      deltaEgp: r.deltaEgp,
      driftAlert: r.driftAlert,
      suggestedNewContributionEgp,
    };
  });

  return {
    totalActualEgp: totalActual,
    hasDriftAlert: rows.some((r) => r.driftAlert),
    rows,
  };
}

export function computePurification(shares: number, dividendPerShare: number, impureRatioPct: number) {
  const gross = Math.max(0, shares) * Math.max(0, dividendPerShare);
  const ratio = Math.max(0, Math.min(100, impureRatioPct)) / 100;
  const purificationAmount = Math.round(gross * ratio * 100) / 100;
  const netHalal = Math.max(0, Math.round((gross - purificationAmount) * 100) / 100);
  return { grossDividend: Math.round(gross * 100) / 100, purificationAmount, netHalal };
}
