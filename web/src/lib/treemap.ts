export interface TreemapItem<T = unknown> {
  id: string;
  label: string;
  sublabel?: string;
  value: number;
  changePct?: number | null;
  badge?: string;
  href?: string;
  meta?: T;
}

export interface TreemapRect<T = unknown> {
  item: TreemapItem<T>;
  x: number;
  y: number;
  w: number;
  h: number;
}

export interface HeatmapStyle {
  bg: string;
  border: string;
  text: string;
}

export function getHeatmapStyle(changePct: number | null | undefined): HeatmapStyle {
  if (changePct == null || !Number.isFinite(changePct) || Math.abs(changePct) < 0.005) {
    return {
      bg: '#334155',
      border: 'rgba(148, 163, 184, 0.3)',
      text: '#ffffff',
    };
  }
  if (changePct >= 3) {
    return {
      bg: '#047857',
      border: 'rgba(52, 211, 153, 0.45)',
      text: '#ffffff',
    };
  }
  if (changePct >= 0.5) {
    return {
      bg: '#059669',
      border: 'rgba(52, 211, 153, 0.35)',
      text: '#ffffff',
    };
  }
  if (changePct > 0) {
    return {
      bg: '#0f766e',
      border: 'rgba(45, 212, 191, 0.32)',
      text: '#ffffff',
    };
  }
  if (changePct <= -3) {
    return {
      bg: '#991b1b',
      border: 'rgba(248, 113, 113, 0.45)',
      text: '#ffffff',
    };
  }
  if (changePct <= -0.5) {
    return {
      bg: '#dc2626',
      border: 'rgba(248, 113, 113, 0.35)',
      text: '#ffffff',
    };
  }
  return {
    bg: '#b91c1c',
    border: 'rgba(248, 113, 113, 0.32)',
    text: '#ffffff',
  };
}

function worstAspectRatio(rowAreas: number[], side: number): number {
  if (rowAreas.length === 0 || side <= 0) return Infinity;
  let sum = 0;
  let maxA = 0;
  let minA = Infinity;
  for (const a of rowAreas) {
    sum += a;
    if (a > maxA) maxA = a;
    if (a < minA) minA = a;
  }
  if (sum <= 0 || minA <= 0) return Infinity;
  const s2 = sum * sum;
  const side2 = side * side;
  return Math.max((side2 * maxA) / s2, s2 / (side2 * minA));
}

export function computeTreemapLayout<T = unknown>(
  items: TreemapItem<T>[],
  aspectRatio = 1.6
): TreemapRect<T>[] {
  if (items.length === 0) return [];

  const positiveWeights = items
    .map((item) => (Number.isFinite(item.value) && item.value > 0 ? item.value : 0))
    .filter((v) => v > 0);
  const fallbackWeight =
    positiveWeights.length > 0
      ? Math.max(1e-6, Math.min(...positiveWeights) * 0.25)
      : 1;

  const normalized = items
    .map((item) => ({
      item,
      weight:
        Number.isFinite(item.value) && item.value > 0 ? item.value : fallbackWeight,
    }))
    .sort((a, b) => b.weight - a.weight);

  const totalWeight = normalized.reduce((acc, entry) => acc + entry.weight, 0);
  if (totalWeight <= 0) return [];

  const totalArea = 100 * 100;
  const entries = normalized.map((entry) => ({
    item: entry.item,
    area: (entry.weight / totalWeight) * totalArea,
  }));

  const rects: TreemapRect<T>[] = [];
  let rx = 0;
  let ry = 0;
  let rw = 100;
  let rh = 100;
  let idx = 0;

  while (idx < entries.length) {
    const shortSide = Math.min(rw * aspectRatio, rh) === rh ? rh : Math.min(rw, rh);
    const row: typeof entries = [];
    const rowAreas: number[] = [];

    while (idx < entries.length) {
      const candidate = entries[idx];
      if (row.length === 0) {
        row.push(candidate);
        rowAreas.push(candidate.area);
        idx++;
        continue;
      }
      const curWorst = worstAspectRatio(rowAreas, shortSide);
      const nextWorst = worstAspectRatio([...rowAreas, candidate.area], shortSide);
      if (nextWorst <= curWorst) {
        row.push(candidate);
        rowAreas.push(candidate.area);
        idx++;
      } else {
        break;
      }
    }

    const rowSum = rowAreas.reduce((s, a) => s + a, 0);
    if (rw >= rh) {
      const rowW = rh > 0 ? rowSum / rh : 0;
      let curY = ry;
      for (let i = 0; i < row.length; i++) {
        const itemH =
          i === row.length - 1
            ? ry + rh - curY
            : rowSum > 0
            ? (row[i].area / rowSum) * rh
            : 0;
        rects.push({
          item: row[i].item,
          x: rx,
          y: curY,
          w: Math.max(0, rowW),
          h: Math.max(0, itemH),
        });
        curY += itemH;
      }
      rx += rowW;
      rw = Math.max(0, rw - rowW);
    } else {
      const rowH = rw > 0 ? rowSum / rw : 0;
      let curX = rx;
      for (let i = 0; i < row.length; i++) {
        const itemW =
          i === row.length - 1
            ? rx + rw - curX
            : rowSum > 0
            ? (row[i].area / rowSum) * rw
            : 0;
        rects.push({
          item: row[i].item,
          x: curX,
          y: ry,
          w: Math.max(0, itemW),
          h: Math.max(0, rowH),
        });
        curX += itemW;
      }
      ry += rowH;
      rh = Math.max(0, rh - rowH);
    }
  }

  return rects;
}
