import { render, waitFor } from '@testing-library/react-native';
import * as Updates from 'expo-updates';
import { UpdateOverlay } from '@/components/UpdateOverlay';
import { useUpdatePhase } from '@/lib/updates/updatePhaseStore';

jest.mock('expo-updates', () => ({
  checkForUpdateAsync: jest.fn(),
  fetchUpdateAsync: jest.fn(),
  reloadAsync: jest.fn(),
}));

describe('UpdateOverlay', () => {
  const originalDev = (globalThis as { __DEV__?: boolean }).__DEV__;

  beforeEach(() => {
    useUpdatePhase.getState().setPhase('idle');
  });

  afterEach(() => {
    (globalThis as { __DEV__?: boolean }).__DEV__ = originalDev;
    jest.clearAllMocks();
  });

  it('no-ops in __DEV__ and releases the startup gate immediately', async () => {
    (globalThis as { __DEV__?: boolean }).__DEV__ = true;
    await render(<UpdateOverlay />);
    expect(Updates.checkForUpdateAsync).not.toHaveBeenCalled();
    expect(useUpdatePhase.getState().phase).toBe('idle');
  });

  it('releases the startup gate to idle when no update is available', async () => {
    (globalThis as { __DEV__?: boolean }).__DEV__ = false;
    (Updates.checkForUpdateAsync as jest.Mock).mockResolvedValue({ isAvailable: false });

    await render(<UpdateOverlay />);

    await waitFor(() => expect(useUpdatePhase.getState().phase).toBe('idle'));
  });

  it('downloads and reloads automatically when an update is available without opening the lock gate', async () => {
    (globalThis as { __DEV__?: boolean }).__DEV__ = false;
    (Updates.checkForUpdateAsync as jest.Mock).mockResolvedValue({ isAvailable: true });
    (Updates.fetchUpdateAsync as jest.Mock).mockResolvedValue({ isNew: true });
    (Updates.reloadAsync as jest.Mock).mockResolvedValue(undefined);

    await render(<UpdateOverlay />);

    await waitFor(() => expect(Updates.reloadAsync).toHaveBeenCalled(), { timeout: 3000 });
    expect(useUpdatePhase.getState().phase).toBe('restarting');
  });
});
