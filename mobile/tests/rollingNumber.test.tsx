import { act, render, screen } from '@testing-library/react-native';
import { useReducedMotion } from 'react-native-reanimated';
import { RollingNumber } from '@/components/ui/RollingNumber';

describe('the rolling number', () => {
  beforeEach(() => jest.mocked(useReducedMotion).mockReturnValue(false));
  afterEach(() => jest.mocked(useReducedMotion).mockReturnValue(true));

  it('is read as the final value only, while old and new digits are both moving', async () => {
    const { rerender } = await render(<RollingNumber value={1000} size={40} />);
    await act(async () => { await rerender(<RollingNumber value={790.9} size={40} />); });
    expect(screen.getByLabelText('790.9')).toBeTruthy();
    expect(screen.queryByLabelText(/1/)).toBeNull();
    expect(screen.queryAllByText(/\d/, { includeHiddenElements: true }).length).toBeGreaterThan(5);
    expect(screen.queryAllByText(/\d/, { includeHiddenElements: false })).toHaveLength(0);
  });
});
