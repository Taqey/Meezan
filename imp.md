# خطة التنفيذ الشاملة — ميزان 2.0 (Meezan Clean-Slate Agency Rebuild)

> هذه الوثيقة هي المرجع التنفيذي الكامل لبناء واجهة **ميزان** الجديدة من الصفر في مجلد `web/` باستخدام **Next.js 15 + React + TypeScript + Tailwind CSS v4 + Framer Motion + GSAP**، مع ترقية الـ Backend (`.NET 10 + EF Core`) بنظام الهوية الكامل (`ASP.NET Core Identity + JWT + Refresh Tokens + Roles`)، دون لمس أو الاعتماد على أي ملف في `frontend/` القديم.

---

## 1. رسمة الفلو الكامل للموقع (Full Site User Flow)

```mermaid
flowchart TD
    USER["الزائر / المستخدم"] --> LAND["/ اللاندينج بيج (Agency 60fps)"]
    USER --> CMDK["Ctrl+K البحث السريع الموحد"]

    LAND -->|"تجربة فورية"| SIM["محاكي خط الأرقام + Wealth Cockpit (Spline 5 سنين)"]
    LAND -->|"تصفح الأسواق"| MKT["/markets بوابة الأسواق (Terminal)"]
    LAND -->|"تعلّم البورصة"| LRN["/learn أكاديمية ميزان (6 مسارات بصرية)"]
    LAND -->|"خطتك المالية"| AST["/assistant المساعد الاقتصادي (ملء الشاشة)"]
    LAND -->|"أدوات الشرعية"| TLS["/tools التطهير + المعايير + المفضلة"]

    AST --> GATE{"هل أكمل التقييم من قبل؟"}
    GATE -->|"لا — أول مرة"| WIZ["وضع ملء الشاشة: أسئلة بناء الشخصية فقط\n(كل الأدوات الأخرى مخفية ومقفولة)"]
    WIZ --> CALC["حساب الصحة المالية + DTI + الطوارئ + المخاطرة"]
    CALC --> DASH["لوحة القيادة الشخصية + خط الأرقام العلوي"]

    DASH --> EXP{"مستوى خبرتك ووقتك؟"}
    EXP -->|"مبتدئ / غير متفرغ"| REC_F["ترشيح أفضل #1 صندوق شرعي لكل فئة"]
    EXP -->|"محترف"| REC_C["الفئات والنسب والمبالغ فقط (بدون ترشيح أسهم)"]

    DASH --> AUTH_PROMPT{"تحب تسجل حساب عشان نحفظ خطتك\nوتضيف استثماراتك الحالية؟"}
    AUTH_PROMPT -->|"تسجيل / دخول"| AUTH["/register أو /login\n(AspNetUsers + JWT + Refresh Token)"]
    AUTH_PROMPT -->|"استمرار كزائر"| GUEST["حفظ محلي + فتح أدوات الداشبورد"]

    AUTH --> DB_SYNC["حفظ في UserFinancialProfiles + فتح محفظتي"]
    DB_SYNC --> DASH
    GATE -->|"نعم (مسجّل أو مكمل)"| DASH

    DASH --> D1["كاش vs تقسيط vs مرابحة (مربوط بالـ DTI)"]
    DASH --> D2["شراء شقة vs إيجار (مربوط بسيولتك)"]
    DASH --> D3["حاسبة الغلا والتضخم (مربوطة بمدخراتك)"]
    DASH --> D4["محاكي الأهداف المالية (Goal Planner)"]
    DASH --> D5["محفظتي الحالية وإعادة التوازن + تنبيه ±10%"]
    DASH --> D6["تصدير وطباعة ملخص الخطة PDF"]

    MKT --> COMP["مقارنة 2–3 صناديق (Comparator)"]
    MKT --> FD["/markets/funds/[slug] تفاصيل الصندوق"]
    MKT --> SD["/markets/stocks/[ticker] تفاصيل السهم\n(Fair Value + P/E + P/B + PEG + دعم/مقاومة + Pre-Buy Checklist + شرعية)"]
    MKT --> ID["/markets/indices/[code] مكونات المؤشر"]

    REC_F --> FD
    CMDK --> FD
    CMDK --> SD
    CMDK --> ID

    LOGIN["/login بحساب Role: Admin"] --> ADM["/admin مركز القيادة الشامل\n(تعديل 100% لكل حقل في الأسهم والصناديق والمؤشرات والشريعة والدروس والإعدادات)"]
```

---

## 2. المعمارية والـ Stack الجديد

| الطبقة | التقنية | التفاصيل |
| :--- | :--- | :--- |
| **الواجهة الجديدة (`web/`)** | Next.js 15 (App Router) + React 19 + TypeScript | بناء من الصفر تماماً في `web/` مع دعم RTL كامل (`dir="rtl"`) وخط `IBM Plex Sans Arabic`. |
| **التصميم والألوان** | Tailwind CSS v4 (60-30-10) | **Light**: `#FAF9F6` · `#FFFFFF` · `#006644` · `#8C5E14` / **Dark**: `#070B12` · `#0F1724` · `#10B981` · `#D4A14A`. |
| **الحركة (60fps)** | Framer Motion + GSAP | `AnimatePresence` + `layoutId` للتبويبات والانتقالات، وـ GSAP لـ Word-Mask Hero وـ Scroll-Lit Manifesto (GPU فقط، بدون `Lenis`). |
| **الهوية والأمان** | ASP.NET Core Identity + JWT + Refresh Tokens | جدول `AspNetUsers`، أدوار `User` و`Admin`، تدوير التوكن (`RefreshToken Rotation`)، وحماية `[Authorize(Roles = "Admin")]`. |
| **الباك إند** | .NET 10 + EF Core + SQL Server | 18 Controller حالية + إضافات الهوية، المحفظة الشخصية، البحث السريع، ترشيح الصناديق، الأكاديمية، و`PegRatio`. |
| **فحص الجودة** | `frontend-design` + `taste-skill` + `motionsites` + `impeccable` | تصميم بدون قوالب AI جاهزة + فحص حي على المتصفح (`1440px` و`390px`) لضمان صفر AI-slop وتباين WCAG AA. |

---

## 3. خريطة الصفحات والمكونات التفصيلية

### أ) الهيدر والبحث السريع (`AppShell`)
- شريط علوي زجاجي نحيف: شعار ميزان الهندسي + 4 روابط (`المساعد الاقتصادي` · `الأسواق` · `أدوات المستثمر` · `الأكاديمية`) + زر **`Ctrl+K` Command Palette** + تبديل Light/Dark + زر حساب المستخدم/تسجيل الدخول أو `ابدأ خطتك`.
- لو المستخدم دوره `Admin` يظهر له رابط مباشر لـ **`/admin`**.

### ب) الصفحة الرئيسية `/` (Agency 60fps Landing Page)
1. **Asymmetric Dribbble Hero + Wealth Cockpit**:
   - يمين: عنوان رئيسي يدخل سطراً بسطر (Word-Mask) + وصف مركز + CTA + أرقام حية من `GET /api/public/overview`.
   - يسار: بطاقة ثروة معدنية داكنة (`Wealth Cockpit`) تضم **SVG Spline Chart** تفاعلي لـ 5 سنوات (Hover Tooltip) + سلايدر الفائض الشهري + أزرار (`متحفظ / متوازن / نمو`) + **خط الأرقام** يتحدث لحظياً.
2. **Scroll-Lit Manifesto**: بيان اقتصادي مصري تضيء كلماته تدريجياً مع السكرول الطبيعي بـ 60fps.
3. **Asymmetric Bento Grid (4 وحدات متنوعة)**: كاش vs تقسيط (بار مقارنة) · شراء شقة vs إيجار (بطاقة داكنة) · التضخم (مقارنة حية مرتبطة بسلايدر الـ Hero) · المسار الذكي (أفضل صندوق للمبتدئ vs الفئات فقط للمحترف).
4. **Live Market Ledger**: شريط المؤشرات المصرية + جدول نظيف لأعلى 6 صناديق أداءً.
5. **Closing Statement**: شريط ختامي داكن (`#0B1320`) بدعوة واضحة.

### ج) المساعد الاقتصادي `/assistant` (ملء الشاشة + بوابة أول مرة)
- **في أول زيارة**: يأخذ الشاشة بالكامل ويعرض **أسئلة بناء الشخصية والوضع المالي فقط** (كل الأدوات والقطاعات الأخرى مخفية ومقفولة تماماً حتى يكمل التقييم).
- **بعد الإكمال (أو عند فتحه لاحقاً لمستخدم مكمل/مسجّل)**: يفتح مباشرة على **لوحة القيادة الشخصية** وبها:
  1. **خط الأرقام العلوي (Allocation Number-Line)** + ترشيح **أفضل #1 صندوق لكل فئة** (`hands_off`) أو **الفئات والأوزان فقط بدون ترشيح أسهم** (`self_directed`).
  2. **دعوة التسجيل الذكية**: *"تحب تسجّل حسابك عشان نحفظ خطتك المالية، وتقدر تضيف استثماراتك الحالية عشان ميزان يقولك تعيد توزيعها إزاي أو توجه فلوسك الجديدة فين؟"*
  3. **الأدوات المفتوحة داخل الداشبورد** (مربوطة بأرقام المستخدم الفعلية):
     - **كاش vs تقسيط vs مرابحة** (اختبار القسط ضد الـ DTI).
     - **شراء شقة vs إيجار + استثمار الفارق**.
     - **حاسبة الغلا والتضخم** (مربوطة بثوابت `/api/settings/public`).
     - **محاكي الأهداف المالية (`Goal Planner`)**: حساب الاستثمار الشهري المطلوب لتحقيق هدف محدد مع احتساب التضخم.
     - **محفظتي الحالية وإعادة التوازن** (للمستخدم المسجّل): مقارنة خط الأرقام الحالي vs المستهدف + مسار **الإضافة بدون بيع** ومسار **إعادة التوازن الكامل** + **تنبيه `±10%` / 90 يوم**.
     - **تصدير وطباعة ملخص الخطة PDF**.

### د) بوابة الأسواق `/markets` والتفاصيل + `/tools`
- **`/markets`**: محطة مالية موحدة بـ 4 تبويبات (`الصناديق` · `الأسهم` · `المؤشرات` · `القطاعات`) + بحث وفلاتر وفرز + **مقارنة الصناديق (`Fund Comparator` لـ 2–3 صناديق جنباً إلى جنب)** + المفضلة.
- **`/markets/funds/[slug]`**: بيانات الصندوق، العوائد، المصاريف، المخاطرة، التصنيف، ومدير الأصول.
- **`/markets/stocks/[ticker]`**: السعر، **مؤشر القيمة العادلة**، **`P/E`, `P/B`, `PEG Ratio`**، **الدعم والمقاومة**، **الآراء الشرعية وتقارير PDF**، و**قائمة الفحص قبل الشراء (`Pre-Buy Checklist`)**.
- **`/markets/indices/[code]`**: ملخص المؤشر ونسبة التوافق الشرعي + جدول المكونات والأوزان.
- **`/tools`**: حاسبة التطهير الشرعي + المعايير الشرعية (AAOIFI / EGX33) + المفضلة.

### هـ) أكاديمية ميزان `/learn` (6 مسارات بصرية + Mini-Quiz + تقدم شخصي)
1. **المسار 1 — أساسيات الفلوس في مصر**: التضخم، الادخار vs الاستثمار، العائد المركب، الطوارئ والديون.
2. **المسار 2 — البورصة والصناديق والاستثمار vs المضاربة**: معنى السهم والصندوق والمؤشر + **الاستثمار vs المضاربة** (الهدف والمدة والأسلوب) + **الأسهم الاستثمارية vs المضاربية** (كيف تكتشفها وتتعامل معها).
3. **المسار 3 — الاستثمار الشرعي والتطهير**: الضوابط الأربعة وحساب التطهير عملياً.
4. **المسار 4 — التحليل الأساسي والمالي**: القوائم المالية، `P/E`, `P/B`, `ROE`, **`PEG Ratio`**، القيمة العادلة وهامش الأمان.
5. **المسار 5 — التحليل الفني والخبري (بالرسوم التفاعلية)**:
   - **تشريح الشمعة اليابانية + أطلس الـ 23 نمطاً كاملة بالرسوم التوضيحية**:
     - **صاعدة (9)**: `Hammer`, `Inverted Hammer`, `Bullish Engulfing`, `Piercing Line`, `Morning Star`, `Three White Soldiers`, `Bullish Harami`, `Tweezer Bottom`, `Dragonfly Doji`.
     - **هابطة (9)**: `Hanging Man`, `Shooting Star`, `Bearish Engulfing`, `Dark Cloud Cover`, `Evening Star`, `Three Black Crows`, `Bearish Harami`, `Tweezer Top`, `Gravestone Doji`.
     - **استمرار وحيرة (5)**: `Doji`, `Long-Legged Doji`, `Spinning Top`, `Marubozu`, `Rising/Falling Three Methods`.
   - **الدعم والمقاومة** (خطوات الرسم + تبادل الأدوار) و**القناة السعرية** (الصاعدة/الهابطة/العرضية وكيفية رسمها يدوياً).
   - **المتوسطات المتحركة**: لازمتها (تحديد الاتجاه، دعم/مقاومة متحركة، `Golden/Death Cross`) وأنواعها (`SMA`, `EMA`, `WMA`, `VWAP`).
   - **المؤشرات الفنية بالصور**: `RSI` · `Stochastic` · `MACD` · `Volume` · `Bollinger Bands` · `ATR` · `OBV` · `Fibonacci Retracement`.
   - **التحليل الخبري والاقتصادي**: قرارات الفائدة، التضخم، ونتائج الأعمال.
6. **المسار 6 — كواليس السوق وحماية المستثمر**: صانع السوق vs الميكر، التجميع والضخ والتصريف (`Pump & Dump`)، علامات السيولة الذكية، وقاعدة **DYOR** (عدم تصديق التوصيات العشوائية).

### و) مركز القيادة `/admin` (`[Authorize(Roles = "Admin")]`)
- **تعديل شامل 100% لكل حقل** عبر **Entity Inspector** في 5 مساحات عمل:
  1. **العمليات والسحب**: إدارة مهام السحب، إعدادات الجدولة، مرشحي الحذف، ولقطات السوق.
  2. **إدارة الأسهم الشاملة**: تعديل كل حقل في السهم (الاسم، الرمز، الحالة، القطاع، المؤشرات، السعر، القيمة العادلة، `P/E`, `P/B`, **`PEG Ratio`**، الدعم والمقاومة، واكتمال البيانات).
  3. **إدارة الصناديق الشاملة**: تعديل كل حقل في الصندوق (الأسماء، الوصف، المدير، الشعار، الشرعية، المميز، المخاطرة، التصنيف والشجرة، النوع، NAV، العوائد، المصاريف، AUM، وتحديث الأسعار).
  4. **الشريعة والأكاديمية**: تعديل الآراء الشرعية وتقارير فيصل/أسطول PDF، وإدارة دروس الأكاديمية.
  5. **ثوابت المساعد والنظام**: تعديل كل ثوابت التضخم والفائدة وحدود DTI والعوائد الاسترشادية.

---

## 4. خطة العمل وتسلسل المهارات الموحّد (7 مراحل)

> **حاكم التصميم المعتمد**: `frontend-design` (Anthropic) + `impeccable` (`craft-floor`, `Persuade` / `Operate` / `Read`, و`detect` + `shot`) — **بدون** `taste-skill` أو `motionsites-web-builder` لمنع أي تعارض.
> **القواعد الإلزامية**:
> - `test-driven-development` في **المرحلة 1 (Auth & Security)** وفي **كل الحاسبات المالية (المرحلة 4 و5)**.
> - `code-review` مبكر للأمان **مباشرة بعد المرحلة 1** + مراجعة نهائية في المرحلة 7.
> - `impeccable detect` + `shot` **بعد كل صفحة واجهة (3، 4، 5، 6، 7)** و`verification-before-completion` في نهاية **كل مرحلة**.

| المرحلة | النطاق | تسلسل المهارات الدقيق | بوابة الخروج (Exit Gate) |
| :---: | :--- | :--- | :--- |
| **0** | **تحضير الباك إند** | `graphify` → `writing-plans` | خريطة Endpoints الباك إند + خطة تفصيلية للمرحلة 1 |
| **1** | **الباك إند والهوية** (`AspNetUsers`, `JWT`, `Refresh`, `Roles`, `Holdings`, `Lessons`, `EarningsGrowthPct`, `PegRatio`, زر رفع CSV/Excel لبيانات النمو والـ PEG) | `codebase-design` → **`test-driven-development`** → `executing-plans` → **`code-review` (مراجعة أمنية فورية)** → `verification-before-completion` | اختبارات Auth وRefresh وRoles خضراء + `dotnet build` و`dotnet test` ناجحة |
| **2** | **تأسيس `web/` ونظام التصميم** (`Next.js 15`, `Tailwind v4`, `AppShell`, `Ctrl+K`, `AuthContext` مع Silent Refresh) | `writing-plans` → **`frontend-design` (Anthropic)** + `impeccable` (`craft-floor`) → `executing-plans` → `verification-before-completion` | `npm run build` ناجح بصفر أخطاء + Auth Silent Refresh شغّال |
| **3** | **صفحة الهبوط (`/`) فقط** (Hero + Wealth Cockpit + Scroll-Lit Manifesto + Bento + Live Ledger) | **`frontend-design` (Anthropic)** → `impeccable` (`Persuade` + `detect` & `shot` على `1440px` و`390px`) → `systematic-debugging` (إن لزم) → `verification-before-completion` | صفر ملاحظات في `impeccable detect` على `/` + مراجعة بصرية ناجحة |
| **4** | **المساعد الاقتصادي (`/assistant`) والحاسبات** (بوابة أول مرة بملء الشاشة، DTI، الكاش/التقسيط/المرابحة، العقار، التضخم، Goal Planner، إعادة التوازن، PDF) | **`test-driven-development`** (اختبارات لكل معادلة مالية أولاً) → **`frontend-design` (Anthropic)** → `impeccable` (`Operate` + `detect` & `shot`) → `verification-before-completion` | كل اختبارات الحاسبات خضراء + صفر ملاحظات `impeccable` على `/assistant` |
| **5** | **بوابة الأسواق (`/markets`) والتفاصيل والأدوات (`/tools`)** (Terminal، Comparator، Pre-Buy Checklist، `PEG`، حاسبة التطهير) | **`test-driven-development`** (حاسبة التطهير) → **`frontend-design` (Anthropic)** → `impeccable` (`Operate` + `detect` & `shot`) → `verification-before-completion` | اختبارات التطهير خضراء + صفر ملاحظات `impeccable` على `/markets` و`/tools` |
| **6** | **أكاديمية ميزان (`/learn`)** (6 مسارات + أطلس الـ 23 شمعة + الدعم والمقاومة والقناة السعرية + المتوسطات والمؤشرات + Mini-Quiz) | `writing-plans` → **`frontend-design` (Anthropic)** → `impeccable` (`Read` + `detect` & `shot`) → `verification-before-completion` | صفر ملاحظات `impeccable` على `/learn` + وضوح الرسوم في Light/Dark |
| **7** | **مركز القيادة (`/admin`) والإغلاق النهائي** (`Entity Inspector 100%` + رفع CSV/Excel للنمو والـ PEG بـ `Role: Admin`) | **`frontend-design` (Anthropic)** → `impeccable` (`Operate` + `detect` & `shot`) → **`code-review` (نهائي)** → `verification-before-completion` → `graphify update .` | `dotnet build` + `npm run build` + `impeccable detect` = 0 أخطاء + حفظ Git |

---

## 5. المرحلة الثانية (Phase 2 Roadmap — خاصة بالأدمن): قارئ القوائم المالية بالـ AI (Gemini API)

> تُنفّذ هذه المرحلة بعد إتمام المراحل الـ 7 الأساسية، وتجعل **ميزان** مستقلاً عن أي مواقع وسيطة عبر استخراج البيانات مباشرة من القوائم المالية الرسمية للشركات المصرية (PDF).

- **المسار في الواجهة**: `/admin/ai-financials` (`Role: Admin` فقط).
- **التقنية**: **Gemini API** (`gemini-api-dev` plugin المثبت) مع **Structured JSON Output**.
- **آلية العمل (Pipeline)**:
  1. الأدمن يرفع ملف القائمة المالية الربع سنوية أو السنوية (PDF عربي/إنجليزي) لأي سهم.
  2. الباك إند يرسل الـ PDF لـ Gemini API لاستخراج الحقول المالية بدقة: الإيرادات، صافي الربح، `EPS`، الأصول، الالتزامات، الديون الربوية، النقدية والإيداعات، حقوق الملكية، التدفق النقدي، والإيرادات غير المتوافقة شرعياً.
  3. السيرفر يحسب تلقائياً: **`Revenue Growth %`، `EPS Growth %`، `PEG Ratio`، `P/E`، `P/B`، `ROE`، القيمة العادلة، ونسب التوافق الشرعي**.
  4. تظهر للأدمن شاشة مقارنة **`قبل ← بعد`** لمراجعة الأرقام، وبضغطة **"اعتماد وتحديث السهم"** تتحدث بيانات السهم في الداتابيز فوراً.
