export async function saveText(text: string, _title: string): Promise<boolean> {
  const url = URL.createObjectURL(new Blob([text], { type: 'text/csv;charset=utf-8' }));
  const link = document.createElement('a');
  link.href = url;
  link.download = 'meezan.csv';
  link.click();
  URL.revokeObjectURL(url);
  return true;
}

export function forgetSavedFile(): void {
  // The browser keeps no copy of its own.
}
