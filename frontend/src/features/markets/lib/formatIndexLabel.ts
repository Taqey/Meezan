import type { IndexRowDto } from '@meezan/core/contracts/market/IndexRowDto';

const PREFERRED_ORDER = ['EGX30', 'EGX33', 'EGX70', 'EGX100', 'EGX35'];

/**
 * Formats an index label cleanly.
 * Per product rules, EGX 33 is always written as "EGX 33" without "الشريعة",
 * and EGX30TR is excluded.
 */
export function formatIndexLabel(code: string, name?: string): string {
  const normalized = code.replace(/\s+/g, '').toUpperCase();
  if (normalized === 'EGX30') return 'EGX 30';
  if (normalized === 'EGX33' || normalized === 'EGX33SHARIAH') return 'EGX 33';
  if (normalized === 'EGX70' || normalized === 'EGX70EWI') return 'EGX 70';
  if (normalized === 'EGX100' || normalized === 'EGX100EWI') return 'EGX 100';
  if (normalized === 'EGX35' || normalized === 'EGX35LV') return 'EGX 35 LV';
  if (normalized === 'TAMAYUZ') return 'Tamayuz';
  const cleanedName = (name ?? code).replace(/الشريعة/g, '').trim();
  return cleanedName || code;
}

export function sortAndFilterIndices(indices: readonly IndexRowDto[]): IndexRowDto[] {
  return indices
    .filter((item) => item.code.replace(/\s+/g, '').toUpperCase() !== 'EGX30TR')
    .slice()
    .sort((a, b) => {
      const codeA = a.code.replace(/\s+/g, '').toUpperCase();
      const codeB = b.code.replace(/\s+/g, '').toUpperCase();
      const idxA = PREFERRED_ORDER.findIndex((prefix) => codeA.startsWith(prefix));
      const idxB = PREFERRED_ORDER.findIndex((prefix) => codeB.startsWith(prefix));
      const rankA = idxA === -1 ? 99 : idxA;
      const rankB = idxB === -1 ? 99 : idxB;
      if (rankA !== rankB) return rankA - rankB;
      return a.code.localeCompare(b.code);
    });
}
