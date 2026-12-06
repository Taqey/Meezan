import curatedPoliciesRaw from '../data/curated-fund-policies.json';

export type FundRangeKey = '1W' | '1M' | '3M' | '6M' | 'YTD' | '1Y' | '3Y' | '5Y';

export interface FundPricePoint {
  date: string;
  price: number;
}

export interface FundAllocationItem {
  label: string;
  rangeText: string;
  maxPct: number;
  minPct?: number;
  operator?: 'range' | 'gte' | 'lte' | 'exact';
  isDefensive?: boolean;
  note?: string;
  color: string;
}

export interface AllocationScenarioSlice {
  label: string;
  pct: number;
  color: string;
  officialLimit: string;
  note?: string;
  mergedDetails?: Array<{ label: string; officialLimit: string; note?: string }>;
}

export interface AllocationScenarios {
  isFlexible: boolean;
  normal: AllocationScenarioSlice[];
  defensive: AllocationScenarioSlice[];
  flexibilitySummary?: string;
}

export interface ProspectusLink {
  label: string;
  url: string;
}

export interface ParsedFundDescription {
  introParagraphs: string[];
  allocations: FundAllocationItem[];
  otherBullets: string[];
  prospectusUrl?: string;
  additionalProspectusUrls?: ProspectusLink[];
}

interface CuratedFundPolicy {
  prospectusUrl?: string;
  additionalProspectusUrls?: ProspectusLink[];
  sourceUrl?: string;
  introParagraphs?: string[];
  allocations?: Omit<FundAllocationItem, 'color'>[];
  otherBullets?: string[];
}

const CURATED_FUND_POLICIES = curatedPoliciesRaw as Record<string, CuratedFundPolicy>;

const ALLOCATION_COLORS = ['#10b981', '#38bdf8', '#d4a14a', '#8b5cf6', '#f43f5e', '#14b8a6'];

function isDefensiveAsset(text: string): boolean {
  return /سيولة|نقدية|ودائع|دخل\s*ثابت|أذون|سندات|صكوك|دين\s*حكوم|حسابات\s*جارية/.test(text);
}

function detectOperator(text: string, numsCount: number): 'range' | 'gte' | 'lte' | 'exact' {
  if (numsCount >= 2) return 'range';
  if (/≥|>=|لا\s*يقل|لا\s*تقل|بحد\s*أدنى|أكثر\s*من|على\s*الأقل/.test(text)) return 'gte';
  if (/≤|<=|لا\s*يتجاوز|لا\s*تتجاوز|لا\s*يزيد|لا\s*تزيد|بحد\s*أقصى|ما\s*يصل\s*إلى|حتى|بما\s*لا\s*يجاوز/.test(text)) {
    return 'lte';
  }
  return 'exact';
}

function formatOfficialLimit(a: FundAllocationItem): string {
  if (a.minPct != null && a.minPct !== a.maxPct) return `${a.minPct}%–${a.maxPct}%`;
  if (a.operator === 'gte') return `≥ ${a.maxPct}%`;
  if (a.operator === 'lte') return `≤ ${a.maxPct}%`;
  return `${a.maxPct}%`;
}

function classifyAssetLabel(clause: string): string | null {
  if (/الذهب|سبائك/.test(clause)) return 'الذهب والسبائك';
  if (/الأسواق\s+الخارجية|الأوراق\s+المالية\s+الأجنبية/.test(clause)) return 'الاستثمارات الخارجية';
  if (/وثائق\s+صناديق|صناديق\s+أخرى|صندوق\s+آخر/.test(clause)) return 'وثائق صناديق استثمار أخرى';
  if (/أدوات\s+الدين\s+الحكومية|أذون\s+وسندات/.test(clause)) return 'أدوات الدين الحكومية';
  if (/دخل\s+(?:ال)?ثابت|أذون|سندات|صكوك|شهادات\s+الادخار/.test(clause)) return 'أدوات الدخل الثابت والصكوك';
  if (/سيولة|نقدية|أدوات\s+نقدية|ودائع|حسابات\s+جارية/.test(clause) && !/الأسهم|أسهم\s+الشركات/.test(clause)) {
    return 'السيولة والودائع البنكية';
  }
  const indexMatch = clause.match(/أسهم\s+مؤشر\s+([A-Za-z0-9]+)/);
  if (indexMatch) return `أسهم مؤشر ${indexMatch[1]}`;
  if (/أسهم|الأسهم|المؤشر/.test(clause)) {
    if (/قطاعه\s+المستهدف|القطاعات|القطاع/.test(clause)) return 'أسهم القطاع المستهدف';
    return 'الأسهم المقيدة';
  }
  if (/سيولة|نقدية|ودائع/.test(clause)) return 'السيولة والودائع البنكية';
  return null;
}

export function parseFundDescription(raw?: string | null, slug?: string | null): ParsedFundDescription {
  const curated = slug ? CURATED_FUND_POLICIES[slug.toLowerCase()] : undefined;
  if (!raw || !raw.trim()) {
    if (curated) {
      return {
        introParagraphs: curated.introParagraphs ?? [],
        allocations: (curated.allocations ?? []).map((a, i) => ({
          ...a,
          color: ALLOCATION_COLORS[i % ALLOCATION_COLORS.length],
        })),
        otherBullets: curated.otherBullets ?? [],
        prospectusUrl: curated.prospectusUrl,
        additionalProspectusUrls: curated.additionalProspectusUrls,
      };
    }
    return { introParagraphs: [], allocations: [], otherBullets: [] };
  }

  const normalized = raw
    .replace(/\r\n/g, '\n')
    .replace(/(حدود التوزيع الاستثماري\s*:?|الهيكل الأساسي للاستثمار\s*:?)/g, '\n$1\n')
    .replace(/\s+-\s+(?=[^\n]*?:)/g, '\n- ');

  const lines = normalized
    .split('\n')
    .map((l) => l.trim())
    .filter(Boolean);

  const introParagraphs: string[] = [];
  const allocations: FundAllocationItem[] = [];
  const otherBullets: string[] = [];

  for (const line of lines) {
    if (/^(حدود التوزيع الاستثماري|الهيكل الأساسي للاستثمار)\s*:?$/i.test(line)) continue;

    const cleanLine = line.replace(/^[-•*]\s*/, '').trim();
    const isBullet = /^[-•*]/.test(line);

    const pctMatches = Array.from(cleanLine.matchAll(/([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%/g));
    const colonIdx = cleanLine.indexOf(':');

    // Format A: Label: ... % ...
    if (pctMatches.length > 0 && colonIdx > 1 && colonIdx < 80) {
      const label = cleanLine.slice(0, colonIdx).trim();
      const rest = cleanLine.slice(colonIdx + 1).trim();

      const nums = pctMatches.map((m) => Number(m[2])).filter((n) => Number.isFinite(n) && n <= 100);
      if (nums.length > 0) {
        const minPct = nums.length >= 2 ? Math.min(...nums) : undefined;
        const maxPct = Math.max(...nums);
        const rangeMatch = rest.match(/^[^،.]+/);
        const rangeText = rangeMatch ? rangeMatch[0].trim() : `${maxPct}%`;
        const note =
          rangeMatch && rest.length > rangeMatch[0].length
            ? rest.slice(rangeMatch[0].length).replace(/^[،.\s]+/, '').trim()
            : undefined;

        allocations.push({
          label,
          rangeText,
          maxPct,
          minPct,
          operator: detectOperator(rest, nums.length),
          isDefensive: isDefensiveAsset(label + ' ' + rest),
          note: note || undefined,
          color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
        });
        continue;
      }
    }

    // Format B: Symbol/percentage-leading line (e.g. "≥ 90% من صافي الأصول أسهم مؤشر EGX33 Shariah")
    const leadingPct = cleanLine.match(
      /^([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%(?:\s*(?:و|إلى|-|–)\s*([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%)?\s+(.+)$/
    );
    if (leadingPct) {
      const n1 = Number(leadingPct[2]);
      const n2 = leadingPct[4] ? Number(leadingPct[4]) : undefined;
      const nums = [n1, ...(n2 != null ? [n2] : [])].filter((n) => Number.isFinite(n) && n <= 100);
      if (nums.length > 0) {
        const tail = leadingPct[5].trim();
        const assetPhraseMatch = tail.match(/^(من\s+(?:صافي|إجمالي)\s+(?:قيمة\s+)?(?:أصول\s+الصندوق|الأصول)|في|إلى)\s+(.+)$/);
        const label = (assetPhraseMatch ? assetPhraseMatch[2] : tail).trim();
        const prefixText = cleanLine.slice(0, cleanLine.length - tail.length).trim();
        const rangeText = assetPhraseMatch ? `${prefixText} ${assetPhraseMatch[1]}`.trim() : prefixText;

        allocations.push({
          label,
          rangeText,
          minPct: nums.length >= 2 ? Math.min(...nums) : undefined,
          maxPct: Math.max(...nums),
          operator: detectOperator(cleanLine, nums.length),
          isDefensive: isDefensiveAsset(label + ' ' + cleanLine),
          color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
        });
        continue;
      }
    }

    // Format C: Numbered parenthetical line (e.g. "1- الاستثمار في الأسهم المدرجة (حتى 90% كحد أقصى)")
    const numberedMatch = cleanLine.match(/^\d+\s*[-.)]\s*(.+?)\s*\(([^)]*%[^)]*)\)(.*)$/);
    if (numberedMatch) {
      const label = numberedMatch[1].trim();
      const rangeText = numberedMatch[2].trim();
      const extraNote = numberedMatch[3].replace(/^[،.\s-]+/, '').trim();
      const numMatches = Array.from(rangeText.matchAll(/(\d+(?:\.\d+)?)\s*%/g))
        .map((m) => Number(m[1]))
        .filter((n) => Number.isFinite(n) && n <= 100);
      if (numMatches.length > 0) {
        allocations.push({
          label,
          rangeText,
          minPct: numMatches.length >= 2 ? Math.min(...numMatches) : undefined,
          maxPct: Math.max(...numMatches),
          operator: detectOperator(rangeText, numMatches.length),
          isDefensive: isDefensiveAsset(label + ' ' + rangeText),
          note: extraNote || undefined,
          color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
        });
        continue;
      }
    }

    if (isBullet) {
      otherBullets.push(cleanLine);
    } else {
      introParagraphs.push(cleanLine);
    }
  }

  // Format D: Prose fallback when no explicit allocation list was found
  if (allocations.length === 0 && introParagraphs.length > 0) {
    const seenLabels = new Set<string>();
    const fullProse = introParagraphs.join('\n');
    const clauses = fullProse
      .split(/[.؛\n]|(?=(?:كما\s+(?:يمكن|يحتفظ)|فيما|بينما|مع\s+تخصيص|إلى\s+جانب|بالإضافة\s+إلى|كذلك\s+و?يجوز|أما\s+الجزء\s+المتبقي|مع\s+إمكانية\s+استثمار|و\s*(?:يمكن\s+استثمار|لا\s*تقل|لا\s*تزيد)))/)
      .map((c) => c.trim())
      .filter(Boolean);

    for (const clause of clauses) {
      const mainClause = clause
        .replace(/[،,]\s*(?:على\s+ألا\s+يتجاوز|وبما\s+لا\s+يجاوز|بشرط\s+ألا\s+يتجاوز|بما\s+لا\s+يزيد).*$/, '')
        .trim();

      if (
        /شركة\s+واحدة|جهة\s+واحدة|القطاع\s+الواحد|إصدار\s+واحد|مجموعة\s+مالية|الأطراف\s+المرتبطة|معامل\s+ارتباط|أتعاب|عمولة|الأوراق\s+المالية\s+لتلك\s+الشركة/.test(
          mainClause
        )
      ) {
        continue;
      }
      const pctMatches = Array.from(mainClause.matchAll(/([≥≤<>]=?)?\s*(\d+(?:\.\d+)?)\s*%/g));
      if (pctMatches.length === 0) continue;

      const nums = pctMatches.map((m) => Number(m[2])).filter((n) => Number.isFinite(n) && n <= 100);
      if (nums.length === 0) continue;

      const label = classifyAssetLabel(mainClause);
      if (!label || seenLabels.has(label)) continue;

      const hasExplicitRange =
        nums.length >= 2 &&
        Math.min(...nums) < Math.max(...nums) &&
        /بين|من\s+\d+|حد\s*أدنى|لا\s*يقل|لا\s*تقل|≥|>=/.test(mainClause);

      seenLabels.add(label);
      allocations.push({
        label,
        rangeText: clause,
        minPct: hasExplicitRange ? Math.min(...nums) : undefined,
        maxPct: Math.max(...nums),
        operator: detectOperator(mainClause, hasExplicitRange ? 2 : 1),
        isDefensive: isDefensiveAsset(label + ' ' + mainClause),
        color: ALLOCATION_COLORS[allocations.length % ALLOCATION_COLORS.length],
      });
    }
  }

  if (curated) {
    const hasCuratedAllocs = Array.isArray(curated.allocations) && curated.allocations.length > 0;
    return {
      introParagraphs: curated.introParagraphs ?? introParagraphs,
      allocations: hasCuratedAllocs
        ? curated.allocations!.map((a, i) => ({
            ...a,
            color: ALLOCATION_COLORS[i % ALLOCATION_COLORS.length],
          }))
        : allocations,
      otherBullets: curated.otherBullets ?? otherBullets,
      prospectusUrl: curated.prospectusUrl,
      additionalProspectusUrls: curated.additionalProspectusUrls,
    };
  }

  return { introParagraphs, allocations, otherBullets };
}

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

export function filterPriceHistoryByRange(
  rawPoints: FundPricePoint[],
  range: FundRangeKey
): { points: FundPricePoint[]; periodReturnPct: number | null } {
  const valid = rawPoints
    .filter((p) => p.date && typeof p.price === 'number' && Number.isFinite(p.price) && p.price > 0)
    .slice()
    .sort((a, b) => a.date.localeCompare(b.date));

  if (valid.length === 0) return { points: [], periodReturnPct: null };

  const lastDate = new Date(valid[valid.length - 1].date);
  let cutoff = new Date(lastDate);

  switch (range) {
    case '1W':
      cutoff.setDate(cutoff.getDate() - 7);
      break;
    case '1M':
      cutoff.setMonth(cutoff.getMonth() - 1);
      break;
    case '3M':
      cutoff.setMonth(cutoff.getMonth() - 3);
      break;
    case '6M':
      cutoff.setMonth(cutoff.getMonth() - 6);
      break;
    case 'YTD':
      cutoff = new Date(lastDate.getFullYear(), 0, 1);
      break;
    case '1Y':
      cutoff.setFullYear(cutoff.getFullYear() - 1);
      break;
    case '3Y':
      cutoff.setFullYear(cutoff.getFullYear() - 3);
      break;
    case '5Y':
      cutoff.setFullYear(cutoff.getFullYear() - 5);
      break;
  }

  const cutoffIso = cutoff.toISOString().slice(0, 10);
  const filtered = valid.filter((p) => p.date.slice(0, 10) >= cutoffIso);
  const points = filtered.length >= 2 ? filtered : valid.slice(-Math.min(valid.length, 2));

  if (points.length < 2 || points[0].price <= 0) {
    return { points, periodReturnPct: null };
  }

  const ret = ((points[points.length - 1].price - points[0].price) / points[0].price) * 100;
  return { points, periodReturnPct: Math.round(ret * 100) / 100 };
}

export interface StartaFundSnapshot {
  slug: string;
  nameAr: string;
  altNameAr?: string;
  nameEn?: string;
  managerAr?: string;
  managerEn?: string;
  latestNav: number | null;
  currency?: string;
  lastNavDate?: string | null;
  return3M?: number | null;
  returnYtd?: number | null;
  return1Y?: number | null;
  return3Y?: number | null;
  return5Y?: number | null;
  logoUrl?: string | null;
}

const AR_STOP_WORDS = new Set(['صندوق', 'استثمار', 'الاستثمار', 'في', 'من', 'ال', 'و', 'ذو', 'ذات']);
const EN_STOP_WORDS = new Set(['fund', 'investment', 'egypt', 'the', 'of', 'for', 'and']);

function normalizeAr(s?: string | null): string {
  if (!s) return '';
  return s
    .replace(/[\u064B-\u065F\u0670]/g, '')
    .replace(/[أإآ]/g, 'ا')
    .replace(/ة/g, 'ه')
    .replace(/ى/g, 'ي')
    .replace(/[^\u0600-\u06FFa-zA-Z0-9\s]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim()
    .toLowerCase();
}

function normalizeEn(s?: string | null): string {
  if (!s) return '';
  return s
    .toLowerCase()
    .replace(/[^a-z0-9\s]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();
}

function tokenizeSignificant(norm: string, isAr: boolean): string[] {
  const stop = isAr ? AR_STOP_WORDS : EN_STOP_WORDS;
  return norm
    .split(' ')
    .map((t) => t.trim())
    .filter((t) => t.length >= 2 && !stop.has(t))
    .map((t) => {
      if (!isAr) return t;
      let normalized = t.startsWith('لل') && t.length >= 4 ? `ال${t.slice(2)}` : t;
      if (normalized.startsWith('ال') && normalized.length >= 4) {
        normalized = normalized.slice(2);
      }
      return normalized;
    })
    .filter((t) => t.length >= 2 && !stop.has(t));
}

/** Reference O(N) implementation: kept as the oracle that the indexed matcher is tested against. */
export function matchStartaFundLinear(
  fund: { slug?: string; nameAr?: string; displayName?: string; nameEn?: string },
  list: StartaFundSnapshot[]
): StartaFundSnapshot | null {
  if (!list || list.length === 0) return null;

  const targetSlug = (fund.slug || '').trim().toLowerCase();
  if (targetSlug) {
    const bySlug = list.find(
      (s) => s.slug.toLowerCase() === targetSlug || s.slug.toLowerCase().endsWith(`-${targetSlug}`)
    );
    if (bySlug) return bySlug;
  }

  const targetArNames = [normalizeAr(fund.displayName), normalizeAr(fund.nameAr)].filter(Boolean);
  const targetEn = normalizeEn(fund.nameEn);

  for (const s of list) {
    const candAr = [normalizeAr(s.nameAr), normalizeAr(s.altNameAr)].filter(Boolean);
    if (targetArNames.some((t) => candAr.includes(t))) return s;
    if (targetEn && normalizeEn(s.nameEn) === targetEn) return s;
  }

  const targetArTokens = new Set(targetArNames.flatMap((t) => tokenizeSignificant(t, true)));
  const targetEnTokens = new Set(tokenizeSignificant(targetEn, false));

  let best: { item: StartaFundSnapshot; score: number } | null = null;
  for (const s of list) {
    const candArTokens = new Set(
      [normalizeAr(s.nameAr), normalizeAr(s.altNameAr)]
        .filter(Boolean)
        .flatMap((t) => tokenizeSignificant(t, true))
    );
    if (targetArTokens.size >= 2 && candArTokens.size >= 2) {
      let inter = 0;
      for (const t of targetArTokens) if (candArTokens.has(t)) inter++;
      const union = targetArTokens.size + candArTokens.size - inter;
      const jaccard = union > 0 ? inter / union : 0;
      if (inter >= 2 && jaccard >= 0.5 && (!best || jaccard > best.score)) {
        best = { item: s, score: jaccard };
      }
    }

    const candEnTokens = new Set(tokenizeSignificant(normalizeEn(s.nameEn), false));
    if (targetEnTokens.size >= 2 && candEnTokens.size >= 2) {
      let inter = 0;
      for (const t of targetEnTokens) if (candEnTokens.has(t)) inter++;
      const union = targetEnTokens.size + candEnTokens.size - inter;
      const jaccard = union > 0 ? inter / union : 0;
      if (inter >= 2 && jaccard >= 0.5 && (!best || jaccard > best.score)) {
        best = { item: s, score: jaccard };
      }
    }
  }

  return best?.item ?? null;
}

type StartaMatchTarget = { slug?: string; nameAr?: string; displayName?: string; nameEn?: string };

export interface StartaMatcher {
  match(fund: StartaMatchTarget): StartaFundSnapshot | null;
}

/**
 * Builds a one-time index over the Starta snapshots so a lookup never re-normalizes every snapshot.
 * Semantics are identical to matchStartaFundLinear (enforced by tests):
 *  1) first snapshot, in list order, whose slug equals the target or ends with `-<target>`;
 *  2) first snapshot whose normalized Arabic or English name equals the target's;
 *  3) best Jaccard token overlap (>= 0.5 and >= 2 shared tokens); strict `>` keeps the earliest on ties.
 */
export function createStartaMatcher(list: StartaFundSnapshot[]): StartaMatcher {
  if (!list || list.length === 0) return { match: () => null };

  const slugFirst = new Map<string, number>();
  const suffixFirst = new Map<string, number>();
  const arFirst = new Map<string, number>();
  const enFirst = new Map<string, number>();
  const arTokens: Array<Set<string>> = [];
  const enTokens: Array<Set<string>> = [];
  const setFirst = (m: Map<string, number>, key: string, index: number) => {
    if (!m.has(key)) m.set(key, index);
  };

  list.forEach((s, i) => {
    const slug = s.slug.toLowerCase();
    setFirst(slugFirst, slug, i);
    for (let p = slug.indexOf('-'); p !== -1; p = slug.indexOf('-', p + 1)) {
      setFirst(suffixFirst, slug.slice(p + 1), i);
    }
    const ar = [normalizeAr(s.nameAr), normalizeAr(s.altNameAr)].filter(Boolean);
    for (const t of ar) setFirst(arFirst, t, i);
    const en = normalizeEn(s.nameEn);
    if (en) setFirst(enFirst, en, i);
    arTokens.push(new Set(ar.flatMap((t) => tokenizeSignificant(t, true))));
    enTokens.push(new Set(tokenizeSignificant(en, false)));
  });

  const minDefined = (...values: Array<number | undefined>): number | undefined => {
    let min: number | undefined;
    for (const v of values) if (v !== undefined && (min === undefined || v < min)) min = v;
    return min;
  };

  const jaccardPass = (
    target: Set<string>,
    candidates: Array<Set<string>>,
    index: number,
    best: { index: number; score: number } | null
  ) => {
    const cand = candidates[index];
    if (target.size >= 2 && cand.size >= 2) {
      let inter = 0;
      for (const t of target) if (cand.has(t)) inter++;
      const union = target.size + cand.size - inter;
      const jaccard = union > 0 ? inter / union : 0;
      if (inter >= 2 && jaccard >= 0.5 && (!best || jaccard > best.score)) {
        return { index, score: jaccard };
      }
    }
    return best;
  };

  return {
    match(fund) {
      const targetSlug = (fund.slug || '').trim().toLowerCase();
      if (targetSlug) {
        const i = minDefined(slugFirst.get(targetSlug), suffixFirst.get(targetSlug));
        if (i !== undefined) return list[i];
      }

      const targetArNames = [normalizeAr(fund.displayName), normalizeAr(fund.nameAr)].filter(Boolean);
      const targetEn = normalizeEn(fund.nameEn);

      const nameHit = minDefined(
        ...targetArNames.map((t) => arFirst.get(t)),
        targetEn ? enFirst.get(targetEn) : undefined
      );
      if (nameHit !== undefined) return list[nameHit];

      const targetArTokens = new Set(targetArNames.flatMap((t) => tokenizeSignificant(t, true)));
      const targetEnTokens = new Set(tokenizeSignificant(targetEn, false));
      if (targetArTokens.size < 2 && targetEnTokens.size < 2) return null;

      let best: { index: number; score: number } | null = null;
      for (let i = 0; i < list.length; i++) {
        best = jaccardPass(targetArTokens, arTokens, i, best);
        best = jaccardPass(targetEnTokens, enTokens, i, best);
      }
      return best ? list[best.index] : null;
    },
  };
}

const startaMatcherCache = new WeakMap<StartaFundSnapshot[], StartaMatcher>();

/**
 * Public matcher. Builds the index once per list instance and reuses it, so every existing caller
 * becomes O(1) per lookup. The list must not be mutated in place after the first call.
 */
export function matchStartaFund(
  fund: StartaMatchTarget,
  list: StartaFundSnapshot[]
): StartaFundSnapshot | null {
  if (!list || list.length === 0) return null;
  let matcher = startaMatcherCache.get(list);
  if (!matcher) {
    matcher = createStartaMatcher(list);
    startaMatcherCache.set(list, matcher);
  }
  return matcher.match(fund);
}

/** Infer basic classification metadata for Starta-only funds not yet in the backend API. */
export function inferStartaFundMeta(s: StartaFundSnapshot): { isIslamic: boolean; typeNameAr: string } {
  const hay = `${s.nameAr || ''} ${s.altNameAr || ''} ${s.nameEn || ''}`;
  const isIslamic = /شريعة|شرعي|إسلام|اسلام|تكافل|البركة|فيصل|مصرف\s*أبوظبي|sharia|islamic|takaful/i.test(hay);
  if (/نقدي|سيولة|money\s*market|cash|youmy|yawmy|yomaty|raseedy|naharda|mazaya/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق نقدي' };
  }
  if (/ذهب|فضة|معادن|gold|silver|precious\s*metal|sabayek|fadda/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق معادن نفيسة' };
  }
  if (/دخل\s*ثابت|استحقاق|سندات|ادخار|فاليو|حالا|معاشي|fixed\s*income|maturity|valu|halan|maashy|cobonat/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق دخل ثابت' };
  }
  if (/متوازن|balanced|tawazon|sanady/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق متوازن' };
  }
  if (/خيري|الرياضة|charitable|sports|ataa/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق خيري' };
  }
  if (/أسهم|فرص|مؤشر|equity|egx|opportunit/i.test(hay)) {
    return { isIslamic, typeNameAr: 'صندوق أسهم' };
  }
  return { isIslamic, typeNameAr: 'صندوق استثماري' };
}

/** Return Starta fund snapshots that do not match any fund in the primary API list. */
export function getUnmatchedStartaFunds<
  T extends { slug?: string; nameAr?: string; displayName?: string; nameEn?: string },
>(apiFunds: T[], startaFunds: StartaFundSnapshot[]): StartaFundSnapshot[] {
  if (!startaFunds || startaFunds.length === 0) return [];
  const matched = new Set<string>();
  for (const f of apiFunds) {
    const m = matchStartaFund(f, startaFunds);
    if (m) matched.add(m.slug);
  }
  return startaFunds.filter((s) => !matched.has(s.slug));
}
