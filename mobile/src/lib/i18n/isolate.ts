/** Keeps a number or a code left to right inside any sentence, so signs never flip. */
export function isolate(text: string): string {
  return `\u2066${text}\u2069`;
}
