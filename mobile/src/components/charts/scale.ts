export interface Scale {
  x(index: number): number;
  y(value: number): number;
  ticks: number[];
  line: string;
}

/** Fits values into a box and picks round grid lines. */
export function scale(values: readonly number[], width: number, height: number, pad: { left: number; right: number; top: number; bottom: number }): Scale {
  const max = Math.max(...values);
  const min = Math.min(...values);
  const unit = 10 ** Math.floor(Math.log10((max - min) / 2 || 1));
  const step = [1, 2, 2.5, 5, 10].map((k) => k * unit).find((k) => (max - min) / k <= 2.6) ?? 1;
  const low = Math.max(0, Math.floor(min / step) * step);
  const high = Math.ceil(max / step) * step;
  const x = (i: number) => pad.left + (width - pad.left - pad.right) * (values.length < 2 ? 0.5 : i / (values.length - 1));
  const y = (v: number) => pad.top + (height - pad.top - pad.bottom) * (1 - (v - low) / (high - low || 1));
  const ticks: number[] = [];
  for (let t = low; t <= high + step / 1000; t += step) ticks.push(t);
  return { x, y, ticks, line: values.map((v, i) => `${i ? 'L' : 'M'}${x(i).toFixed(1)} ${y(v).toFixed(1)}`).join('') };
}
