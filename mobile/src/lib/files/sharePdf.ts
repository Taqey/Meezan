import * as Print from 'expo-print';
import * as Sharing from 'expo-sharing';

/** Draws the page on the phone and opens the share sheet. Nothing is sent anywhere by the app. */
export async function sharePdf(html: string, title: string): Promise<boolean> {
  if (!(await Sharing.isAvailableAsync())) return false;
  const { uri } = await Print.printToFileAsync({ html });
  await Sharing.shareAsync(uri, { mimeType: 'application/pdf', dialogTitle: title, UTI: 'com.adobe.pdf' });
  return true;
}
