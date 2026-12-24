/** "EGX30" reads "EGX 30"; an index without a number keeps the last word of its name. */
export function indexName(code: string, name: string): string {
  if (/^EGX/.test(code)) return code.replace(/^EGX ?/, 'EGX ').replace('-', ' ');
  const words = name.trim().split(/\s+/);
  return (/index$/i.test(words[words.length - 1] ?? '') ? words[0] : words[words.length - 1]) ?? name;
}
