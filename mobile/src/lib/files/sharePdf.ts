import * as Print from 'expo-print';
import * as Sharing from 'expo-sharing';

/** Draws the page on the phone and opens the share sheet, falling back to system print if sharing is unavailable. */
export async function sharePdf(html: string, title: string): Promise<boolean> {
  if (await Sharing.isAvailableAsync()) {
    const { uri } = await Print.printToFileAsync({ html });
    await Sharing.shareAsync(uri, { mimeType: 'application/pdf', dialogTitle: title, UTI: 'com.adobe.pdf' });
    return true;
  }
  await Print.printAsync({ html });
  return true;
}
