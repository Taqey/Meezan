import * as Print from 'expo-print';
import * as Sharing from 'expo-sharing';
import { sharePdf } from '@/lib/files/sharePdf';

jest.mock('expo-print', () => ({
  printToFileAsync: jest.fn(),
  printAsync: jest.fn(),
}));
jest.mock('expo-sharing', () => ({
  isAvailableAsync: jest.fn(),
  shareAsync: jest.fn(),
}));

describe('sharePdf', () => {
  beforeEach(() => { jest.clearAllMocks(); });

  it('renders to file and opens share sheet when sharing is available', async () => {
    (Sharing.isAvailableAsync as jest.Mock).mockResolvedValue(true);
    (Print.printToFileAsync as jest.Mock).mockResolvedValue({ uri: 'file:///plan.pdf' });

    const ok = await sharePdf('<html></html>', 'Plan');

    expect(ok).toBe(true);
    expect(Print.printToFileAsync).toHaveBeenCalledWith({ html: '<html></html>' });
    expect(Sharing.shareAsync).toHaveBeenCalledWith('file:///plan.pdf', expect.objectContaining({ mimeType: 'application/pdf', dialogTitle: 'Plan' }));
  });

  it('falls back to Print.printAsync when sharing is unavailable', async () => {
    (Sharing.isAvailableAsync as jest.Mock).mockResolvedValue(false);

    const ok = await sharePdf('<html></html>', 'Plan');

    expect(ok).toBe(true);
    expect(Print.printAsync).toHaveBeenCalledWith({ html: '<html></html>' });
    expect(Sharing.shareAsync).not.toHaveBeenCalled();
  });
});
