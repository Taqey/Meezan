import type { AllocationScenarioSlice, AllocationScenarios, FundAllocationItem } from './types';
import { formatOfficialLimit } from './description-parser';

function distributeTo100(
  items: FundAllocationItem[],
  targets: number[],
  floors: number[],
  caps: number[]
): number[] {
  const n = items.length;
  if (n === 0) return [];
  const pcts = targets.map((t, i) => Math.max(floors[i], Math.min(caps[i], t)));
  let diff = Math.round((100 - pcts.reduce((s, v) => s + v, 0)) * 10) / 10;

  if (Math.abs(diff) > 0.01) {
    // Adjust non-primary or flexible items proportionally within [floor, cap]
    const order = items
      .map((_, idx) => idx)
      .sort((a, b) => (diff > 0 ? caps[b] - pcts[b] - (caps[a] - pcts[a]) : pcts[b] - floors[b] - (pcts[a] - floors[a])));

    for (const idx of order) {
      if (Math.abs(diff) <= 0.01) break;
      if (diff > 0) {
        const room = Math.max(0, caps[idx] - pcts[idx]);
        const add = Math.min(diff, room);
        pcts[idx] = Math.round((pcts[idx] + add) * 10) / 10;
        diff = Math.round((diff - add) * 10) / 10;
      } else {
        const room = Math.max(0, pcts[idx] - floors[idx]);
        const sub = Math.min(-diff, room);
        pcts[idx] = Math.round((pcts[idx] - sub) * 10) / 10;
        diff = Math.round((diff + sub) * 10) / 10;
      }
    }
  }

  // Final integer-friendly normalization to exact 100
  const rounded = pcts.map((p) => Math.round(p));
  const roundDiff = 100 - rounded.reduce((s, v) => s + v, 0);
  if (roundDiff !== 0) {
    const idx = rounded.reduce((best, val, i, arr) => (val > arr[best] ? i : best), 0);
    rounded[idx] = Math.max(0, rounded[idx] + roundDiff);
  }
  return rounded;
}

function buildScenarioSlices(
  allocations: FundAllocationItem[],
  pcts: number[],
  ambiguousIndices: number[]
): AllocationScenarioSlice[] {
  const ambigSet = new Set(ambiguousIndices);
  const ambigSum = ambiguousIndices.reduce((s, i) => s + (pcts[i] ?? 0), 0);
  const shouldMerge = ambiguousIndices.length >= 2 && ambigSum > 0;
  const firstAmbigIdx = ambiguousIndices[0] ?? -1;

  const slices: AllocationScenarioSlice[] = [];
  for (let i = 0; i < allocations.length; i++) {
    const a = allocations[i];
    if (shouldMerge && ambigSet.has(i)) {
      if (i === firstAmbigIdx) {
        slices.push({
          label: ambiguousIndices.map((idx) => allocations[idx].label).join(' + '),
          pct: ambigSum,
          color: a.color,
          officialLimit: 'موزعة بينهما حسب رؤية المدير',
          mergedDetails: ambiguousIndices.map((idx) => ({
            label: allocations[idx].label,
            officialLimit: formatOfficialLimit(allocations[idx]),
            note: allocations[idx].note,
          })),
        });
      }
      continue;
    }

    slices.push({
      label: a.label,
      pct: pcts[i] ?? 0,
      color: a.color,
      officialLimit: formatOfficialLimit(a),
      note: a.note,
    });
  }
  return slices;
}

export function computeAllocationScenarios(
  allocations: FundAllocationItem[],
  rawDesc?: string | null
): AllocationScenarios {
  if (allocations.length === 0) {
    return { isFlexible: false, normal: [], defensive: [] };
  }

  const floors = allocations.map((a) => (a.operator === 'gte' ? a.maxPct : a.minPct ?? 0));
  const caps = allocations.map((a) => (a.operator === 'gte' ? 100 : a.maxPct));
  const totalCaps = caps.reduce((s, c) => s + c, 0);
  const candidateFlexible =
    allocations.length >= 2 &&
    (totalCaps > 100 ||
      allocations.some((_, i) => floors[i] < caps[i]) ||
      /تخفيض\s+هذه\s+النسبة|ظروف\s+السوق|رؤية\s+مدير\s+الاستثمار|النزول\s+عن\s+الحد\s+الأدنى/.test(rawDesc ?? ''));

  const primaryIdx = Math.max(
    0,
    allocations.findIndex((a) => !a.isDefensive)
  );

  // Normal scenario: maximize primary equity/growth asset within remaining floors
  const otherFloorsSum = floors.reduce((s, f, idx) => (idx === primaryIdx ? s : s + f), 0);
  const primaryTarget = Math.min(caps[primaryIdx], Math.max(floors[primaryIdx], 100 - otherFloorsSum));
  const remainingNormal = Math.max(0, 100 - primaryTarget - otherFloorsSum);
  const flexibleOtherIndices = allocations
    .map((a, idx) => (idx !== primaryIdx && !(a.isDefensive && a.operator === 'gte') ? idx : -1))
    .filter((i) => i >= 0);
  const flexibleOtherCapsSum = flexibleOtherIndices.reduce((s, i) => s + caps[i], 0);

  const normalTargets = allocations.map((a, idx) => {
    if (idx === primaryIdx) return primaryTarget;
    if (a.isDefensive && a.operator === 'gte') return floors[idx];
    if (flexibleOtherCapsSum <= 0) return floors[idx];
    const share = (caps[idx] / flexibleOtherCapsSum) * remainingNormal;
    return floors[idx] + Math.min(caps[idx] - floors[idx], share);
  });

  const normalPcts = distributeTo100(allocations, normalTargets, floors, caps);
  const normalAmbiguous =
    remainingNormal > 0 && flexibleOtherIndices.length >= 2 && flexibleOtherCapsSum > remainingNormal
      ? flexibleOtherIndices
      : [];
  const normal = buildScenarioSlices(allocations, normalPcts, normalAmbiguous);

  if (!candidateFlexible) {
    return { isFlexible: false, normal, defensive: normal };
  }

  // Defensive / volatility scenario:
  // 1) Reserve floors for growth items & `gte` cash-floor items (e.g. السيولة >= 5%)
  // 2) Expand `lte` / range defensive items (e.g. أدوات الدخل الثابت / أسواق النقد) up to their caps
  // 3) Only if budget still remains after `lte` defensive items hit their caps, expand `gte` defensive items
  const expandDefIndices = allocations
    .map((a, i) => (a.isDefensive && a.operator !== 'gte' ? i : -1))
    .filter((i) => i >= 0);
  const gteDefIndices = allocations
    .map((a, i) => (a.isDefensive && a.operator === 'gte' ? i : -1))
    .filter((i) => i >= 0);

  const growthFloorSum = allocations.reduce((s, a, i) => (a.isDefensive ? s : s + floors[i]), 0);
  const gteDefFloorSum = gteDefIndices.reduce((s, i) => s + floors[i], 0);
  const expandBudget = Math.max(0, 100 - growthFloorSum - gteDefFloorSum);
  const rawExpandSum = expandDefIndices.reduce((s, i) => s + caps[i], 0);
  const usedExpandSum = Math.min(expandBudget, rawExpandSum);
  const leftoverForGteDef = Math.max(0, expandBudget - usedExpandSum);
  const rawGteExtra = gteDefIndices.reduce((s, i) => s + Math.max(0, caps[i] - floors[i]), 0);

  const defTargets = allocations.map((a, idx) => {
    if (!a.isDefensive) return floors[idx];
    if (a.operator !== 'gte') {
      if (rawExpandSum <= expandBudget) return caps[idx];
      return rawExpandSum > 0 ? (caps[idx] / rawExpandSum) * expandBudget : 0;
    }
    const extraRoom = Math.max(0, caps[idx] - floors[idx]);
    const extra = rawGteExtra > 0 ? (extraRoom / rawGteExtra) * leftoverForGteDef : 0;
    return floors[idx] + Math.min(extraRoom, extra);
  });

  const defPcts = distributeTo100(allocations, defTargets, floors, caps);
  const defAmbiguous =
    expandBudget > 0 && expandDefIndices.length >= 2 && rawExpandSum > expandBudget ? expandDefIndices : [];
  const defensive = buildScenarioSlices(allocations, defPcts, defAmbiguous);

  const hasDiff =
    normal.length !== defensive.length ||
    normal.some((s, i) => s.pct !== defensive[i].pct || s.label !== defensive[i].label);
  if (!hasDiff) {
    return { isFlexible: false, normal, defensive: normal };
  }

  const primaryNorm = normal[0];
  const primaryDef = defensive[0];
  const defensiveTotal = Math.max(0, 100 - (primaryDef?.pct ?? 0));
  const flexibilitySummary =
    primaryNorm && primaryDef && primaryNorm.pct > primaryDef.pct
      ? `توزيع مرن حسب ظروف السوق: في الوضع الطبيعي يتركز ${primaryNorm.pct}% في ${primaryNorm.label}، وعند تقلبات السوق يمكن خفضه إلى ${primaryDef.pct}% ورفع الأدوات الدفاعية والسيولة إلى ${defensiveTotal}%.`
      : `توزيع مرن وفق رؤية مدير الاستثمار وظروف السوق ضمن الحدود المعتمدة في نشرة الاكتتاب.`;

  return {
    isFlexible: true,
    normal,
    defensive,
    flexibilitySummary,
  };
}

