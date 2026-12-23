/** Reads a typed number, Arabic digits included. */
export function parseNumber(text: string): number {
  const latin = text.replace(/[٠-٩]/g, (d) => String('٠١٢٣٤٥٦٧٨٩'.indexOf(d))).replace(/٫/g, '.').replace(/[^\d.]/g, '');
  return Math.max(0, Number.parseFloat(latin) || 0);
}
