const DECIMALS = 3;

/** Next weight after a key, kept as text so "12." can be typed. `fresh` means the shown weight is a suggestion that typing replaces. */
export function typeWeight(current: string, key: string, fresh = false): string {
  const text = fresh ? '' : current;
  if (key === 'del') return text.slice(0, -1);
  if (key === '.') return text.includes('.') ? text : `${text || '0'}.`;
  const next = text === '0' ? key : text + key;
  const [whole = '', part = ''] = next.split('.');
  return whole.length > 5 || part.length > DECIMALS ? text : next;
}
