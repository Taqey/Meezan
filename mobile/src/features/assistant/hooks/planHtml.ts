import { palette } from '@/lib/theme/palette';

/** Paper is always light. */
const ink = palette.light;

export interface PlanPage {
  lang: 'ar' | 'en';
  title: string;
  date: string;
  nature: string;
  natureNote: string;
  amounts: readonly (readonly [string, string])[];
  heads: readonly string[];
  rows: readonly { color: string; percent: number; cells: readonly string[] }[];
  sections: readonly { title: string; lines: readonly string[] }[];
  legal: string;
}

const safe = (text: string) => text.replace(/[&<>"']/g, (c) => `&#${c.charCodeAt(0)};`);

/** One printed page. It loads nothing from the network: the phone's own fonts write the Arabic. */
export function planHtml(p: PlanPage): string {
  const dir = p.lang === 'ar' ? 'rtl' : 'ltr';
  return `<!doctype html><html lang="${p.lang}" dir="${dir}"><head><meta charset="utf-8"><title>${safe(p.title)}</title><style>
@page{size:A4;margin:16mm}
*{box-sizing:border-box}
body{margin:0;font:12pt/1.6 system-ui,sans-serif;color:${ink.text};-webkit-print-color-adjust:exact;print-color-adjust:exact}
h1{font-size:24pt;margin:0;line-height:1.3}h2{font-size:14pt;margin:18pt 0 4pt}p{margin:2pt 0}.small{color:${ink.muted};font-size:10.5pt}
.bar{display:flex;height:14pt;border-radius:7pt;overflow:hidden;margin:12pt 0}
table{width:100%;border-collapse:collapse}th,td{text-align:start;padding:6pt 4pt;border-bottom:1px solid ${ink.separator};vertical-align:top}th{font-size:10.5pt;color:${ink.muted}}tr{break-inside:avoid}
.key{display:inline-block;width:9pt;height:9pt;border-radius:9pt;margin-inline-end:6pt}
</style></head><body>
<h1>${safe(p.title)}</h1><p class="small">${safe(p.date)}</p>
<h2>${safe(p.nature)}</h2><p>${safe(p.natureNote)}</p>
${p.amounts.map(([name, value]) => `<p>${safe(name)}: <b><bdi>${safe(value)}</bdi></b></p>`).join('')}
<div class="bar">${p.rows.map((r) => `<div style="width:${r.percent}%;background:${r.color}"></div>`).join('')}</div>
<table><thead><tr>${p.heads.map((h) => `<th>${safe(h)}</th>`).join('')}</tr></thead><tbody>${p.rows.map((r) => `<tr>${r.cells.map((cell, i) => `<td>${i ? '' : `<span class="key" style="background:${r.color}"></span>`}<bdi>${safe(cell)}</bdi></td>`).join('')}</tr>`).join('')}</tbody></table>
${p.sections.map((s) => `<h2>${safe(s.title)}</h2>${s.lines.map((line) => `<p>${safe(line)}</p>`).join('')}`).join('')}
<p class="small" style="margin-top:20pt">${safe(p.legal)}</p>
</body></html>`;
}
