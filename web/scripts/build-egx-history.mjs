import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const WEB_DIR = path.resolve(__dirname, '..');
const INDEX_CSV_PATH = path.join(WEB_DIR, 'data', 'egx100-ewi.csv');
const OUTPUT_PATH = path.join(WEB_DIR, 'public', 'data', 'egx-history.json');

const FROM_DATE = '2020-01-01';
const PERIOD1 = Math.floor(Date.parse(`${FROM_DATE}T00:00:00Z`) / 1000);
const PERIOD2 = Math.floor(Date.now() / 1000) + 86400;

const EGX_CATALOG = [
  // بنوك
  { ticker: 'COMI', nameAr: 'البنك التجاري الدولي', sector: 'بنوك' },
  { ticker: 'ADIB', nameAr: 'مصرف أبوظبي الإسلامي', sector: 'بنوك' },
  { ticker: 'CIEB', nameAr: 'بنك كريدي أجريكول مصر', sector: 'بنوك' },
  { ticker: 'FAIT', nameAr: 'بنك فيصل الإسلامي المصري', sector: 'بنوك' },
  { ticker: 'SAUD', nameAr: 'بنك البركة مصر', sector: 'بنوك' },
  { ticker: 'QNBA', nameAr: 'بنك قطر الوطني الأهلي', sector: 'بنوك' },
  { ticker: 'HDBK', nameAr: 'بنك التعمير والإسكان', sector: 'بنوك' },
  { ticker: 'EXPA', nameAr: 'البنك المصري لتنمية الصادرات', sector: 'بنوك' },
  { ticker: 'EGBE', nameAr: 'البنك المصري الخليجي', sector: 'بنوك' },
  { ticker: 'CANA', nameAr: 'بنك قناة السويس', sector: 'بنوك' },
  { ticker: 'UBEE', nameAr: 'المصرف المتحد', sector: 'بنوك' },

  // خدمات مالية غير مصرفية
  { ticker: 'HRHO', nameAr: 'مجموعة إي إف جي القابضة', sector: 'خدمات مالية' },
  { ticker: 'BTFH', nameAr: 'بلتون القابضة', sector: 'خدمات مالية' },
  { ticker: 'CICH', nameAr: 'سي آي كابيتال القابضة', sector: 'خدمات مالية' },
  { ticker: 'ATLC', nameAr: 'التوفيق للتأجير التمويلي', sector: 'خدمات مالية' },
  { ticker: 'CNFN', nameAr: 'كونتكت المالية القابضة', sector: 'خدمات مالية' },
  { ticker: 'VALU', nameAr: 'يو للتمويل الاستهلاكي (فاليو)', sector: 'خدمات مالية' },
  { ticker: 'ASPI', nameAr: 'أسباير كابيتال القابضة', sector: 'خدمات مالية' },
  { ticker: 'OIH', nameAr: 'أوراسكوم للاستثمار القابضة', sector: 'خدمات مالية' },
  { ticker: 'EKHO', nameAr: 'القابضة المصرية الكويتية', sector: 'خدمات مالية' },
  { ticker: 'EKHOA', nameAr: 'القابضة المصرية الكويتية (جنيه)', sector: 'خدمات مالية' },
  { ticker: 'CCAP', nameAr: 'القلعة للاستثمارات المالية', sector: 'خدمات مالية' },
  { ticker: 'RAYA', nameAr: 'راية القابضة للاستثمارات', sector: 'خدمات مالية' },
  { ticker: 'ACTF', nameAr: 'أكت فاينانشال', sector: 'خدمات مالية' },
  { ticker: 'OFH', nameAr: 'أوراسكوم المالية القابضة', sector: 'خدمات مالية' },

  // عقارات
  { ticker: 'TMGH', nameAr: 'مجموعة طلعت مصطفى القابضة', sector: 'عقارات' },
  { ticker: 'PHDC', nameAr: 'بالم هيلز للتعمير', sector: 'عقارات' },
  { ticker: 'EMFD', nameAr: 'إعمار مصر للتنمية', sector: 'عقارات' },
  { ticker: 'MASR', nameAr: 'مدينة مصر للإسكان والتعمير', sector: 'عقارات' },
  { ticker: 'HELI', nameAr: 'مصر الجديدة للإسكان والتعمير', sector: 'عقارات' },
  { ticker: 'ORHD', nameAr: 'أوراسكوم للتنمية مصر', sector: 'عقارات' },
  { ticker: 'OCDI', nameAr: 'السادس من أكتوبر للتنمية (سوديك)', sector: 'عقارات' },
  { ticker: 'ZMID', nameAr: 'زهراء المعادي للاستثمار', sector: 'عقارات' },
  { ticker: 'ELSH', nameAr: 'الشمس للإسكان والتعمير', sector: 'عقارات' },
  { ticker: 'UNIT', nameAr: 'المتحدة للإسكان والتعمير', sector: 'عقارات' },
  { ticker: 'MENA', nameAr: 'مينا للاستثمار السياحي والعقاري', sector: 'عقارات' },
  { ticker: 'EGTS', nameAr: 'المصرية للمنتجعات السياحية', sector: 'عقارات' },
  { ticker: 'NHPS', nameAr: 'العمران للاستثمار العقاري', sector: 'عقارات' },
  { ticker: 'DAPH', nameAr: 'التعمير والاستشارات الهندسية', sector: 'عقارات' },

  // بيتروكيماويات وأسمدة
  { ticker: 'ABUK', nameAr: 'أبوقير للأسمدة', sector: 'بيتروكيماويات' },
  { ticker: 'MFPC', nameAr: 'مصر لإنتاج الأسمدة (موبكو)', sector: 'بيتروكيماويات' },
  { ticker: 'SKPC', nameAr: 'سيدي كرير للبتروكيماويات', sector: 'بيتروكيماويات' },
  { ticker: 'AMOC', nameAr: 'الإسكندرية للزيوت المعدنية (أموك)', sector: 'بيتروكيماويات' },
  { ticker: 'EGCH', nameAr: 'الصناعات الكيماوية المصرية (كيما)', sector: 'بيتروكيماويات' },
  { ticker: 'ICFC', nameAr: 'الدولية للأسمدة والكيماويات', sector: 'بيتروكيماويات' },
  { ticker: 'EFIC', nameAr: 'المالية والصناعية المصرية', sector: 'بيتروكيماويات' },
  { ticker: 'KZPC', nameAr: 'كفر الزيات للمبيدات', sector: 'بيتروكيماويات' },
  { ticker: 'PAIN', nameAr: 'البويات والصناعات الكيماوية (باكين)', sector: 'بيتروكيماويات' },

  // مواد بناء وأسمنت وتعدين
  { ticker: 'ARCC', nameAr: 'الأسمنت العربية', sector: 'مواد بناء' },
  { ticker: 'MBSC', nameAr: 'أسمنت مصر بني سويف', sector: 'مواد بناء' },
  { ticker: 'SCEM', nameAr: 'أسمنت سيناء', sector: 'مواد بناء' },
  { ticker: 'SVCE', nameAr: 'أسمنت جنوب الوادي', sector: 'مواد بناء' },
  { ticker: 'MCQE', nameAr: 'مصر للأسمنت - قنا', sector: 'مواد بناء' },
  { ticker: 'LCSW', nameAr: 'ليسيكو مصر', sector: 'مواد بناء' },
  { ticker: 'PRCL', nameAr: 'العامة لمنتجات الخزف والصيني', sector: 'مواد بناء' },
  { ticker: 'ECAP', nameAr: 'العز للسيراميك والبورسلين (الجوهرة)', sector: 'مواد بناء' },
  { ticker: 'ESRS', nameAr: 'حديد عز', sector: 'مواد بناء' },
  { ticker: 'EGAL', nameAr: 'مصر للألومنيوم', sector: 'مواد بناء' },
  { ticker: 'ASCM', nameAr: 'أسيك للتعدين', sector: 'مواد بناء' },
  { ticker: 'ORAS', nameAr: 'أوراسكوم كونستراكشون', sector: 'مواد بناء' },
  { ticker: 'ENGC', nameAr: 'الصناعات الهندسية المعمارية (أيكون)', sector: 'مواد بناء' },
  { ticker: 'GCCC', nameAr: 'جيزة عامة للمقاولات', sector: 'مواد بناء' },

  // أغذية ومشروبات وزراعة
  { ticker: 'EFID', nameAr: 'إيديتا للصناعات الغذائية', sector: 'أغذية' },
  { ticker: 'JUFO', nameAr: 'جهينة للصناعات الغذائية', sector: 'أغذية' },
  { ticker: 'DOMT', nameAr: 'الصناعات الغذائية العربية (دومتي)', sector: 'أغذية' },
  { ticker: 'OLFI', nameAr: 'عبور لاند للصناعات الغذائية', sector: 'أغذية' },
  { ticker: 'EAST', nameAr: 'الشرقية للدخان (إيسترن كومباني)', sector: 'أغذية' },
  { ticker: 'SUGR', nameAr: 'الدلتا للسكر', sector: 'أغذية' },
  { ticker: 'POUL', nameAr: 'القاهرة للدواجن', sector: 'أغذية' },
  { ticker: 'MPCO', nameAr: 'المنصورة للدواجن', sector: 'أغذية' },
  { ticker: 'ISMQ', nameAr: 'الإسماعيلية مصر للدواجن', sector: 'أغذية' },
  { ticker: 'AFMC', nameAr: 'مطاحن ومخابز الإسكندرية', sector: 'أغذية' },
  { ticker: 'CEFM', nameAr: 'مطاحن مصر الوسطى', sector: 'أغذية' },
  { ticker: 'UEFM', nameAr: 'مطاحن مصر العليا', sector: 'أغذية' },
  { ticker: 'AJWA', nameAr: 'أجواء للصناعات الغذائية', sector: 'أغذية' },
  { ticker: 'MOSC', nameAr: 'مصر للزيوت والصابون', sector: 'أغذية' },

  // اتصالات وتكنولوجيا
  { ticker: 'ETEL', nameAr: 'المصرية للاتصالات', sector: 'تكنولوجيا واتصالات' },
  { ticker: 'EFIH', nameAr: 'إي فاينانس للاستثمارات المالية والرقمية', sector: 'تكنولوجيا واتصالات' },
  { ticker: 'FWRY', nameAr: 'فوري لتكنولوجيا البنوك والمدفوعات', sector: 'تكنولوجيا واتصالات' },
  { ticker: 'RACC', nameAr: 'راية لخدمات مراكز الاتصالات', sector: 'تكنولوجيا واتصالات' },
  { ticker: 'EMRI', nameAr: 'إم إم جروب للصناعة والتجارة', sector: 'تكنولوجيا واتصالات' },
  { ticker: 'MTIE', nameAr: 'إم إم جروب (MTIE)', sector: 'تكنولوجيا واتصالات' },

  // رعاية صحية وأدوية
  { ticker: 'CLHO', nameAr: 'مستشفى كليوباترا', sector: 'طبي وأدوية' },
  { ticker: 'ISPH', nameAr: 'ابن سينا فارما', sector: 'طبي وأدوية' },
  { ticker: 'RMDA', nameAr: 'العاشر من رمضان للصناعات الدوائية (راميدا)', sector: 'طبي وأدوية' },
  { ticker: 'PHAR', nameAr: 'المصرية الدولية للصناعات الدوائية (إيبيكو)', sector: 'طبي وأدوية' },
  { ticker: 'SPMD', nameAr: 'سبيد ميديكال', sector: 'طبي وأدوية' },
  { ticker: 'MCRO', nameAr: 'ماكرو جروب للمستحضرات الطبية', sector: 'طبي وأدوية' },
  { ticker: 'OCPH', nameAr: 'أكتوبر فارما', sector: 'طبي وأدوية' },
  { ticker: 'AXPH', nameAr: 'الإسكندرية للأدوية', sector: 'طبي وأدوية' },
  { ticker: 'MPCI', nameAr: 'ممفيس للأدوية', sector: 'طبي وأدوية' },
  { ticker: 'NIPH', nameAr: 'النيل للأدوية', sector: 'طبي وأدوية' },
  { ticker: 'CPCI', nameAr: 'القاهرة للأدوية', sector: 'طبي وأدوية' },

  // صناعة وكابلات وهندسة
  { ticker: 'SWDY', nameAr: 'السويدي إليكتريك', sector: 'صناعة وكابلات' },
  { ticker: 'ELEC', nameAr: 'الكابلات الكهربائية المصرية', sector: 'صناعة وكابلات' },
  { ticker: 'GBCO', nameAr: 'جي بي كورب', sector: 'صناعة وكابلات' },
  { ticker: 'DSCW', nameAr: 'دايس للملابس الجاهزة', sector: 'صناعة وكابلات' },
  { ticker: 'ORWE', nameAr: 'النساجون الشرقيون', sector: 'صناعة وكابلات' },
  { ticker: 'KABO', nameAr: 'النصر للملابس والمنسوجات (كابو)', sector: 'صناعة وكابلات' },
  { ticker: 'ACGC', nameAr: 'العربية لحليج الأقطان', sector: 'صناعة وكابلات' },
  { ticker: 'UNIP', nameAr: 'يونيفرسال لصناعة مواد التعبئة', sector: 'صناعة وكابلات' },
  { ticker: 'RKT', nameAr: 'العامة لصناعة الورق (راكتا)', sector: 'صناعة وكابلات' },

  // نقل وشحن وموانئ
  { ticker: 'ALCN', nameAr: 'الإسكندرية لتداول الحاويات', sector: 'نقل وشحن' },
  { ticker: 'CSAG', nameAr: 'القناة للتوكيلات الملاحية', sector: 'نقل وشحن' },
  { ticker: 'ETRS', nameAr: 'المصرية لخدمات النقل (إيجيترانس)', sector: 'نقل وشحن' },
  { ticker: 'AMIA', nameAr: 'الملاحة الوطنية / العربية للخدمات', sector: 'نقل وشحن' },
  { ticker: 'UEGC', nameAr: 'الصعيد العامة للمقاولات', sector: 'مواد بناء' },

  // طاقة ومرافق وتعليم وسياحة
  { ticker: 'TAQA', nameAr: 'طاقة عربية', sector: 'طاقة ومرافق' },
  { ticker: 'MOIL', nameAr: 'ماريديف للخدمات الملاحية والبترولية', sector: 'طاقة ومرافق' },
  { ticker: 'CIRA', nameAr: 'القاهرة للاستثمار والتنمية العقارية (سيرا)', sector: 'خدمات وتعليم' },
  { ticker: 'TALM', nameAr: 'تعليم لخدمات الإدارة', sector: 'خدمات وتعليم' },
  { ticker: 'MPRC', nameAr: 'مدينة الإنتاج الإعلامي', sector: 'خدمات وتعليم' },
  { ticker: 'EGAS', nameAr: 'مصر للغاز الطبيعي', sector: 'طاقة ومرافق' },
  { ticker: 'BINV', nameAr: 'بي إنفستمنتس القابضة', sector: 'خدمات مالية' },
  { ticker: 'ADCI', nameAr: 'العربية للأدوية', sector: 'طبي وأدوية' },
];

function cleanBidi(s) {
  return String(s)
    .replace(/[\u200E\u200F\u202A-\u202E\u2066-\u2069\uFEFF"]/g, '')
    .trim();
}

function parseEgx100Csv() {
  const raw = fs.readFileSync(INDEX_CSV_PATH, 'utf8');
  const lines = raw.trim().split(/\r?\n/);
  const map = new Map();
  for (let i = 1; i < lines.length; i++) {
    // Split CSV line respecting quoted numbers like "53,767.31"
    const cols = [];
    let cur = '';
    let inQuotes = false;
    for (const ch of lines[i]) {
      if (ch === '"') {
        inQuotes = !inQuotes;
      } else if (ch === ',' && !inQuotes) {
        cols.push(cur);
        cur = '';
      } else {
        cur += ch;
      }
    }
    cols.push(cur);
    if (cols.length < 2) continue;

    const dateClean = cleanBidi(cols[0]);
    const m = dateClean.match(/^(\d{1,2})[-/](\d{1,2})[-/](\d{4})$/);
    if (!m) continue;
    const iso = `${m[3]}-${m[2].padStart(2, '0')}-${m[1].padStart(2, '0')}`;
    if (iso < FROM_DATE) continue;

    const close = Number(cleanBidi(cols[1]).replace(/,/g, ''));
    if (Number.isFinite(close) && close > 0) {
      map.set(iso, Number(close.toFixed(2)));
    }
  }
  return map;
}

async function fetchYahooSeries(ticker) {
  const url = `https://query1.finance.yahoo.com/v8/finance/chart/${encodeURIComponent(
    `${ticker}.CA`
  )}?period1=${PERIOD1}&period2=${PERIOD2}&interval=1d`;

  for (let attempt = 0; attempt < 2; attempt++) {
    try {
      const res = await fetch(url, {
        headers: {
          'User-Agent': 'Mozilla/5.0 (Windows NT 10.0; Win64; x64)',
          Accept: 'application/json',
        },
      });
      if (res.status === 429) {
        await new Promise((r) => setTimeout(r, 800));
        continue;
      }
      if (!res.ok) return null;
      const json = await res.json();
      const result = json?.chart?.result?.[0];
      const timestamps = result?.timestamp;
      const closes = result?.indicators?.quote?.[0]?.close;
      if (!Array.isArray(timestamps) || !Array.isArray(closes)) return null;

      const map = new Map();
      for (let i = 0; i < timestamps.length; i++) {
        const c = closes[i];
        if (typeof c !== 'number' || !Number.isFinite(c) || c <= 0) continue;
        const iso = new Date(timestamps[i] * 1000).toISOString().slice(0, 10);
        if (iso < FROM_DATE) continue;
        map.set(iso, Number(c.toFixed(4)));
      }
      return map.size >= 60 ? map : null;
    } catch {
      if (attempt === 1) return null;
    }
  }
  return null;
}

async function main() {
  console.log('Parsing EGX 100 EWI index CSV...');
  const indexMap = parseEgx100Csv();
  console.log(`EGX 100 EWI sessions from ${FROM_DATE}: ${indexMap.size}`);

  // Deduplicate catalog by ticker
  const seen = new Set();
  const catalog = EGX_CATALOG.filter((item) => {
    if (seen.has(item.ticker)) return false;
    seen.add(item.ticker);
    return true;
  });

  console.log(`Fetching ${catalog.length} EGX stocks from Yahoo Finance (${FROM_DATE} -> today)...`);
  const fetched = [];
  const CONCURRENCY = 6;
  for (let i = 0; i < catalog.length; i += CONCURRENCY) {
    const batch = catalog.slice(i, i + CONCURRENCY);
    const results = await Promise.all(
      batch.map(async (item) => {
        const map = await fetchYahooSeries(item.ticker);
        return map ? { ...item, map } : null;
      })
    );
    for (const r of results) {
      if (r) fetched.push(r);
    }
  }

  // Build unified sorted master date table
  const dateSet = new Set(indexMap.keys());
  for (const s of fetched) {
    for (const d of s.map.keys()) dateSet.add(d);
  }
  const dates = Array.from(dateSet).sort();
  const dateToIdx = new Map(dates.map((d, idx) => [d, idx]));

  const encodePairs = (map) =>
    Array.from(map.entries())
      .sort((a, b) => a[0].localeCompare(b[0]))
      .map(([d, v]) => [dateToIdx.get(d), v]);

  const payload = {
    updatedAt: new Date().toISOString().slice(0, 10),
    fromDate: FROM_DATE,
    dates,
    index: {
      code: 'EGX100EWI',
      name: 'EGX 100 متساوي الأوزان',
      pairs: encodePairs(indexMap),
    },
    stocks: fetched
      .map((s) => ({
        ticker: s.ticker,
        nameAr: s.nameAr,
        sector: s.sector,
        pairs: encodePairs(s.map),
      }))
      .sort((a, b) => a.ticker.localeCompare(b.ticker)),
  };

  fs.mkdirSync(path.dirname(OUTPUT_PATH), { recursive: true });
  fs.writeFileSync(OUTPUT_PATH, JSON.stringify(payload));
  const sizeKb = Math.round(fs.statSync(OUTPUT_PATH).size / 1024);
  console.log(`Saved ${fetched.length}/${catalog.length} stocks + EGX 100 EWI (${dates.length} dates) -> ${OUTPUT_PATH} (${sizeKb} KB)`);
}

main().catch((err) => {
  console.error(err);
  process.exit(1);
});
