import { render, screen } from '@testing-library/react-native';
import { HealthScore } from '@/features/assistant/components/HealthScore';
import { ar } from '@/lib/i18n/ar';

const bare = (text: string) => text.replace(/[\u2066-\u2069\u200E\u200F]/g, '');

it.each([[39, 'weak'], [40, 'work'], [79, 'good'], [80, 'excellent']] as const)('reads %i with its group and what it means', async (score, band) => {
  await render(<HealthScore score={score} />);
  const label = String(screen.getByTestId('health-score').props.accessibilityLabel);
  expect(bare(label)).toBe(`${score} من 100، ${ar[`health.band.${band}`]}. ${ar[`health.means.${band}`]}`);
});
