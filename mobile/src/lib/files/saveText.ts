import { File, Paths } from 'expo-file-system';
import * as Sharing from 'expo-sharing';

const target = () => new File(Paths.cache, 'meezan.csv');

/** Hands a CSV file to the phone's share sheet. False when the phone cannot share. */
export async function saveText(text: string, title: string): Promise<boolean> {
  if (!(await Sharing.isAvailableAsync())) return false;
  const file = target();
  file.create({ overwrite: true });
  file.write(text);
  await Sharing.shareAsync(file.uri, { mimeType: 'text/csv', dialogTitle: title, UTI: 'public.comma-separated-values-text' });
  return true;
}

/** The copy used for sharing does not stay behind after signing out. */
export function forgetSavedFile(): void {
  try {
    const file = target();
    if (file.exists) file.delete();
  } catch {
    // A file that is already gone needs nothing.
  }
}
