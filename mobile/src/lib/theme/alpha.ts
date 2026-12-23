/** Mixes a hex colour with transparency: alpha('#112233', .13). */
export function alpha(hex: string, amount: number): string {
  return hex.slice(0, 7) + Math.round(Math.max(0, Math.min(1, amount)) * 255).toString(16).padStart(2, '0');
}
