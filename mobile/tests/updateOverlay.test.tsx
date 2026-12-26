import { render, waitFor } from '@testing-library/react-native';
import * as Updates from 'expo-updates';
import { UpdateOverlay } from '@/components/UpdateOverlay';

jest.mock('expo-updates', () => ({
  checkForUpdateAsync: jest.fn(),
  fetchUpdateAsync: jest.fn(),
  reloadAsync: jest.fn(),
}));

describe('UpdateOverlay', () => {
  const originalDev = (globalThis as { __DEV__?: boolean }).__DEV__;

  afterEach(() => {
    (globalThis as { __DEV__?: boolean }).__DEV__ = originalDev;
    jest.clearAllMocks();
  });

  it('no-ops in __DEV__', async () => {
    (globalThis as { __DEV__?: boolean }).__DEV__ = true;
    await render(<UpdateOverlay />);
    expect(Updates.checkForUpdateAsync).not.toHaveBeenCalled();
  });

  it('downloads and reloads automatically when an update is available', async () => {
    (globalThis as { __DEV__?: boolean }).__DEV__ = false;
    (Updates.checkForUpdateAsync as jest.Mock).mockResolvedValue({ isAvailable: true });
    (Updates.fetchUpdateAsync as jest.Mock).mockResolvedValue({ isNew: true });
    (Updates.reloadAsync as jest.Mock).mockResolvedValue(undefined);

    await render(<UpdateOverlay />);

    await waitFor(() => expect(Updates.reloadAsync).toHaveBeenCalled(), { timeout: 3000 });
  });
});
