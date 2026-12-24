/** The browser's own print window saves it as a PDF. */
export async function sharePdf(html: string, title: string): Promise<boolean> {
  document.getElementById('print')?.remove();
  const frame = document.createElement('iframe');
  frame.id = 'print';
  frame.title = title;
  frame.style.cssText = 'position:fixed;width:0;height:0;border:0';
  frame.srcdoc = html;
  await new Promise((done) => { frame.onload = done; document.body.append(frame); });
  frame.contentWindow?.print();
  return true;
}
