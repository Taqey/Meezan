export interface Tile<T> {
  item: T;
  x: number;
  y: number;
  width: number;
  height: number;
}

/** Squarified treemap: every area follows its size and stays as close to a square as it can. */
export function squarify<T>(items: readonly { item: T; size: number }[], width: number, height: number): Tile<T>[] {
  const total = items.reduce((sum, x) => sum + x.size, 0) || 1;
  const areas = items.map((x) => ({ item: x.item, area: (x.size / total) * width * height }));
  const out: Tile<T>[] = [];
  let x = 0; let y = 0; let w = width; let h = height; let i = 0;
  const worst = (row: { area: number }[], sum: number, side: number) => Math.max(...row.map((r) => Math.max((side * side * r.area) / (sum * sum), (sum * sum) / (side * side * r.area))));
  while (i < areas.length) {
    const side = Math.min(w, h);
    const first = areas[i++];
    if (!first) break;
    const row = [first];
    let sum = first.area;
    for (let next = areas[i]; next; next = areas[i]) {
      if (worst([...row, next], sum + next.area, side) > worst(row, sum, side)) break;
      row.push(next); sum += next.area; i++;
    }
    const thick = sum / side;
    let along = 0;
    for (const r of row) {
      const length = r.area / thick;
      out.push(w >= h ? { item: r.item, x, y: y + along, width: thick, height: length } : { item: r.item, x: x + along, y, width: length, height: thick });
      along += length;
    }
    if (w >= h) { x += thick; w -= thick; } else { y += thick; h -= thick; }
  }
  return out;
}
