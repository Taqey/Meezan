/** Lets a name keep its own direction without moving the words around it. */
export function isolateName(text: string): string {
  return `\u2068${text}\u2069`;
}
