export type AssetLogoKind = 'stock' | 'bank' | 'manager';

export function resolveAssetLogo(kind: AssetLogoKind, codeOrSlug?: string | null): string | null {
  if (!codeOrSlug) return null;
  const clean = codeOrSlug.trim();
  if (!clean) return null;

  if (kind === 'stock') {
    return `/logos/stocks/${clean.toUpperCase()}.svg`;
  }
  if (kind === 'bank') {
    return `/logos/banks/${clean.toLowerCase()}.png`;
  }
  return `/logos/managers/${clean.toLowerCase()}.png`;
}
