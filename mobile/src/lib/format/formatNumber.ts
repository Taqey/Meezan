/** 1234.5 becomes "1,234.5", or "1,234.50" when `fixed`, as prices are written. The minus sign is the real one. */
export function formatNumber(value: number, digits = 2, fixed = false): string {
  const scale = 10 ** digits;
  const abs = Math.round(Math.abs(value) * scale) / scale;
  const [whole = '0', part] = (fixed ? abs.toFixed(digits) : String(abs)).split('.');
  const text = whole.replace(/\B(?=(\d{3})+(?!\d))/g, ',') + (part ? `.${part}` : '');
  return (value < 0 && abs !== 0 ? '\u2212' : '') + text;
}
