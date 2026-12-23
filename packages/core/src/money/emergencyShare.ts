/** Part of the surplus that goes to the emergency fund while it fills. */
export function emergencyShare(saved: number, target: number, monthlyNeed: number): number {
  if (saved >= target) return 0;
  if (saved < monthlyNeed) return 1;
  if (saved * 3 < target) return 0.75;
  return saved * 3 < target * 2 ? 0.5 : 0.25;
}
