import type { MapTileDto } from '@meezan/core/contracts/market/MapTileDto';

export interface TreemapCell {
  key: string;
  name: string;
  size: number;
  weightPct: number;
  changePct?: number;
  tone: 'strong-up' | 'up' | 'flat' | 'down' | 'strong-down';
}

export function getTileTone(changePct?: number): TreemapCell['tone'] {
  if (changePct === undefined || !Number.isFinite(changePct) || Math.abs(changePct) < 0.15) {
    return 'flat';
  }
  if (changePct >= 2.5) return 'strong-up';
  if (changePct > 0) return 'up';
  if (changePct <= -2.5) return 'strong-down';
  return 'down';
}

export function buildTreemapLayout(tiles: readonly MapTileDto[], maxTiles = 18): TreemapCell[] {
  const valid = tiles
    .filter((tile) => Number.isFinite(tile.size) && tile.size > 0)
    .slice()
    .sort((a, b) => b.size - a.size)
    .slice(0, maxTiles);

  const total = valid.reduce((sum, tile) => sum + tile.size, 0);
  if (total <= 0) return [];

  return valid.map((tile) => ({
    key: tile.key,
    name: tile.name,
    size: tile.size,
    weightPct: Math.max(4, Math.round((tile.size / total) * 1000) / 10),
    changePct: tile.changePct,
    tone: getTileTone(tile.changePct),
  }));
}
