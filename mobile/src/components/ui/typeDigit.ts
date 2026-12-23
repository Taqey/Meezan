/** Next amount after a key. `fresh` means the shown number is a suggestion that typing replaces. Seven digits at most. */
export function typeDigit(current: number, key: string, fresh = false): number {
  if (key === 'del') return fresh ? 0 : Math.floor(current / 10);
  const next = Number(`${fresh ? '' : current || ''}${key}`);
  return String(next).length > 7 ? current : next;
}
