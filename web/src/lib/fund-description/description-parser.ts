import curatedPoliciesRaw from '../../data/curated-fund-policies.json';
import { ALLOCATION_COLORS, type CuratedFundPolicy, type FundAllocationItem, type ParsedFundDescription } from './types';

const CURATED_FUND_POLICIES = curatedPoliciesRaw as Record<string, CuratedFundPolicy>;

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

export function formatOfficialLimit(a: FundAllocationItem): string {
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

