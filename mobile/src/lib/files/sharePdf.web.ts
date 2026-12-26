/** The browser's own print window saves it as a PDF, with a popup fallback if the hidden iframe cannot print. */
export async function sharePdf(html: string, title: string): Promise<boolean> {
  document.getElementById('print')?.remove();
  const frame = document.createElement('iframe');
  frame.id = 'print';
  frame.title = title;
  frame.style.cssText = 'position:fixed;width:0;height:0;border:0;opacity:0';
  frame.srcdoc = html;
  await new Promise<void>((done) => {
    const timer = setTimeout(done, 800);
    frame.onload = () => { clearTimeout(timer); done(); };
    document.body.append(frame);
  });
  const win = frame.contentWindow;
  if (win) {
    win.focus();
    win.print();
    return true;
  }
  const popup = window.open('', '_blank');
  if (!popup) return false;
  popup.document.open();
  popup.document.write(html);
  popup.document.close();
  popup.focus();
  popup.print();
  return true;
}
