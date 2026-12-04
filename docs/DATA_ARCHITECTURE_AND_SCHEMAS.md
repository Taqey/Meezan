# معمارية البيانات والـ Schemas ذات الـ 4 طبقات — مشروع ميزان (Meezan)

توثيق كامل لبنية التخزين والكاشينج متعددة الطبقات (**Polyglot Persistence + Multi-Layer Caching**) في مشروع ميزان، مع شرح تدفق القراءة والكتابة (**Read / Write / Invalidation Flow**) بين الطبقات الأربع.

---

## 1. النظرة العامة ومخطط التدفق (4-Layer Architecture)

```mermaid
flowchart TD
    Client["المستخدم / Next.js Frontend"] -->|"HTTPS + Accept-Encoding: br, gzip"| RL["Sliding-Window Rate Limiter (300 req/min global · 20 req/min auth)"]
    RL --> L1["L1: ASP.NET OutputCache (Pre-compressed Brotli in RAM · < 1 ms)"]
    L1 -->|"Cache Hit"| Client
    L1 -->|"Cache Miss"| Ctrl["WebApi Controllers / MediatR"]

    Ctrl -->|"1. Check L2"| L2["L2: Redis Cloud (Distributed Cache + Locks · meezan:*)"]
    L2 -->|"Hit"| L1
    L2 -->|"Miss (or Fallback to IMemoryCache)"| Router{"نوع البيانات؟"}

    Router -->|"Time-Series NAV / Stock Snapshots / Fund Graph / Sync Logs"| L3["L3: MongoDB Atlas (meezan_nosql — Primary NoSQL Read+Write)"]
    Router -->|"Users, Portfolios, Stocks/Funds/Indices Reference, Settings"| L4["L4: SQL Server (db69223 — ACID Source of Truth)"]

    L3 -->|"Populate L2 (5–10m TTL)"| L2
    L4 -->|"Populate L1 (60–300s TTL)"| L1
```

---

## 2. Layer 1 — ASP.NET OutputCache (Edge In-Memory Pre-compressed)

يتم تسجيلها في [WebApiPerformanceExtensions.cs](file:///d:/borsa/Meezan/Meezan/backend/src/Meezan.WebApi/Extensions/WebApiPerformanceExtensions.cs) وتعمل **قبل** `UseResponseCompression()` لتخزين استجابات **Brotli (`br`)** المضغوطة جاهزة في الذاكرة (توفير **94.3%** من حجم `/api/stocks` و**77.2%** من `/api/funds`).

| Policy Name | TTL | Vary Keys | Cache Tag | الـ Endpoints المغطاة |
| :--- | :--- | :--- | :--- | :--- |
| `MarketRead60` | `60s` | `Query(*)`, `Header("Accept-Encoding")` | `"market"` | `/api/stocks`, `/api/stocks/{ticker}/*`, `/api/funds`, `/api/funds/stats`, `/api/funds/slug/{slug}`, `/api/indices`, `/api/market-snapshots`, `/api/public/overview`, `/api/nosql/funds/*`, `/api/nosql/stocks/*` |
| `MarketRead300` | `300s` | `Query(*)`, `Header("Accept-Encoding")` | `"market"` | `/api/sectors`, `/api/funds/types`, `/api/funds/managers`, `/api/funds/classification-tree` |

- **الحدود**: `MaximumBodySize = 8 MB`، `SizeLimit = 128 MB`.
- **الإبطال الفوري (Invalidation)**: عند استدعاء `POST /api/market-snapshots/refresh` يتم تنفيذ `EvictByTagAsync("market")` لمسح كاش السوق فوراً.

---

## 3. Layer 2 — Redis Cloud (Distributed Cache & Locks)

تُدار عبر [HybridRedisCacheService.cs](file:///d:/borsa/Meezan/Meezan/backend/src/Meezan.Infrastructure/Caching/HybridRedisCacheService.cs) على **Redis Cloud** (`redis-13222.c293.eu-central-1-1.ec2.cloud.redislabs.com:13222`) مع **Fallback تلقائي إلى `IMemoryCache`** لو انقطع الاتصال.

### Key Schema Table (`KeyPrefix = "meezan:"`)

| Key Pattern | Data Type | Value Schema | TTL | الاستخدام |
| :--- | :--- | :--- | :--- | :--- |
| `meezan:nosql:fund-hist:{slug}:{range}` | `STRING` (JSON) | `List<NoSqlNavPoint>` (`[{ date, nav }]`) | `5 min` | كاش سلاسل الأسعار التاريخية فوق MongoDB |
| `meezan:nosql:fund-graph:{slug}:d{depth}` | `STRING` (JSON) | `List<NoSqlFundGraphNode>` | `10 min` | كاش نتائج الـ `$graphLookup` للصناديق المشابهة |
| `meezan:nosql:stock:{ticker}` | `STRING` (JSON) | `NoSqlStockSnapshot` (`price, pe, peg, growth`) | `5 min` | كاش لقطات التقييم والنمو للسهم |
| `meezan:lock:{lockKey}` | `STRING` (`"1"`) | Distributed Mutex (`SET ... NX EX`) | حسب المهمة | منع تشغيل نفس الـ Sync / Scraper مرتين بالتوازي |

---

## 4. Layer 3 — MongoDB Atlas (`meezan_nosql` — Primary NoSQL)

تُدار عبر [MongoMarketStore.cs](file:///d:/borsa/Meezan/Meezan/backend/src/Meezan.Infrastructure/NoSql/MongoMarketStore.cs) وتُعد **المصدر الأول للقراءة والكتابة** للبيانات التاريخية ولقطات السكرابينج وعلاقات التشابه واللوجات.

### 4.1 `fund_nav_history` (Time-Series Collection — `115,479` نقطة)
- **خيارات الإنشاء**: `timeField: "date"`, `metaField: "slug"`, `granularity: "hours"`.
- **Index**: `{ slug: 1, date: -1 }`.
```json
{
  "_id": "ObjectId(...)",
  "slug": "2734-pharos-investment-fund-1",
  "date": "ISODate('2026-12-02T00:00:00Z')",
  "nav": "Decimal128('777.78')"
}
```

### 4.2 `stock_snapshots` (Document Collection — `220` سهم)
- **Index**: `{ ticker: 1 }` (**Unique**).
```json
{
  "_id": "ObjectId(...)",
  "ticker": "PHDC",
  "price": "Decimal128('11.36')",
  "peRatio": "Decimal128('7.95')",
  "pegRatio": "Decimal128('0.145')",
  "earningsGrowthPct": "Decimal128('54.7')",
  "revenueGrowthPct": "Decimal128('42.2')",
  "updatedAtUtc": "ISODate('2026-12-04T07:55:00Z')"
}
```

### 4.3 `fund_graph_nodes` (Graph Collection via `$graphLookup` — `206` عقدة)
- **Indexes**: `{ slug: 1 }` (**Unique**), `{ similarSlugs: 1 }`.
```json
{
  "_id": "ObjectId(...)",
  "slug": "2734-pharos-investment-fund-1",
  "nameAr": "صندوق فاروس الأول",
  "managerAr": "فاروس لإدارة الاصول",
  "latestNav": "Decimal128('777.78')",
  "return1Y": "Decimal128('47.7377')",
  "similarSlugs": [
    "2738-abc-bank-egypt-fund",
    "6145-mubasher-misr-equity-fund-mubasher-equity",
    "..."
  ]
}
```
- **استعلام الـ Graph (`$graphLookup`)**: يبدأ من `slug` المطلوب، ويتتبع `similarSlugs` لعمق `maxDepth` (1–3 مستويات) ليعيد شبكة الصناديق المشابهة مرتبة بالعمق ثم العائد السنوي.

### 4.4 `sync_audit_logs` (TTL Collection — حذف تلقائي بعد 30 يوم)
- **Index**: `{ createdAtUtc: 1 }` مع `expireAfterSeconds: 2592000` (30 يوماً).
```json
{
  "_id": "ObjectId(...)",
  "source": "MongoSeeder",
  "action": "InitialSeed",
  "itemsAffected": 426,
  "success": true,
  "message": "Seeded 206 fund graphs, 115,479 NAV points, and 220 stock snapshots",
  "createdAtUtc": "ISODate('2026-12-04T07:55:00Z')"
}
```

---

## 5. Layer 4 — SQL Server (`db69223` — ACID Source of Truth)

تُدار عبر [ApplicationDbContext.cs](file:///d:/borsa/Meezan/Meezan/backend/src/Meezan.Infrastructure/Persistence/ApplicationDbContext.cs) باستخدام `AddDbContextPool(..., poolSize: 128)`.

### الجداول الأساسية النشطة (تبقى في SQL Server للأبد)
1. **الهوية ومساحة عمل المستخدم (Identity & Workspace)**:
   - `AspNetUsers` (`Id`, `Email`, `FullName`, `PasswordHash`, `CreatedAtUtc`)
   - `AspNetRoles` (`User`, `Admin`), `AspNetUserRoles`
   - `RefreshTokens` (`TokenHash` Unique, `UserId`, `ExpiresAtUtc`, `RevokedAtUtc`, `ReplacedByTokenHash`)
   - `UserFinancialProfiles` (`UserId` Unique — الدخل الشهري، المصروفات، نسبة الطوارئ، التزامات التقسيط)
   - `UserPortfolioHoldings` (`UserId`, `Bucket`, `AssetName`, `CurrentValueEgp`)
2. **البيانات المرجعية للأسهم والشرعية والمؤشرات**:
   - `Sectors`, `Indices`, `Stocks`, `IndexConstituents`, `UploadHistories`
   - `StockMarketData` (`PeRatio`, `PbRatio`, `PegRatio`, `Eps`, `BookValue`, `ClosingPrice`, ...)
   - `StockFairValues`, `StockFairValueMethods`, `StockSupportResistance`, `MarketIndexSnapshots`
   - `ShariahCompliances`, `ShariahSourceOpinions`, `StockShariahMetrics`
3. **الصناديق والتصنيف والإعدادات**:
   - `Funds`, `FundAnalyses`, `FundCategories`, `FundCategoryOverrides`, `FundTypeDefinitions`, `FundTypeOverrides`
   - `FundClassificationNodes`, `FundClassificationOverrides`
   - `SystemSettings`, `JobSettings`, `LearningLessons`

### الجداول الثقيلة المؤرشفة الجاهزة للحذف (عند موافقتك فقط)
*(تم نقل دورها لـ MongoDB Atlas كمصدر أول؛ لم يُحذف أي جدول بعد)*:
- `FundPriceHistories` ← بديلها `fund_nav_history` (Time-Series في MongoDB)
- `ScrapeRunLogs` ← بديلها `sync_audit_logs` (TTL 30 يوم في MongoDB)
- `FundSyncLogs` و`FundSyncLogDetails` ← بديلهم `sync_audit_logs`
- `ShariahRefreshLogs` ← بديلها `sync_audit_logs`
- `FundSimilars` ← بديلها `fund_graph_nodes` (`$graphLookup`)

---

## 6. تدفق القراءة والكتابة بين الطبقات (Sequence Flow)

```mermaid
sequenceDiagram
    autonumber
    participant C as Client / Frontend
    participant L1 as L1 OutputCache (RAM)
    participant L2 as L2 Redis Cloud
    participant L3 as L3 MongoDB Atlas
    participant L4 as L4 SQL Server

    Note over C,L4: سيناريو 1: قراءة تاريخ صندوق أو شبكة تشابه
    C->>L1: GET /api/nosql/funds/{slug}/history?range=1Y
    alt L1 Hit (< 1 ms)
        L1-->>C: 200 OK (Pre-compressed Brotli bytes)
    else L1 Miss
        L1->>L2: GetAsync("nosql:fund-hist:...")
        alt L2 Hit (~15-30 ms)
            L2-->>L1: Cached JSON
            L1-->>C: Compress (br), Cache in L1 (60s), Return 200
        else L2 Miss
            L2->>L3: Query Time-Series / $graphLookup
            L3-->>L2: Store in Redis (5-10m TTL)
            L2-->>L1: Return payload
            L1-->>C: Compress (br), Cache in L1 (60s), Return 200
        end
    end

    Note over C,L4: سيناريو 2: عملية مالية أو حساب مستخدم (ACID)
    C->>L4: POST /api/me/holdings or /api/auth/login
    L4-->>C: ACID Commit in SQL Server -> 200 OK

    Note over C,L4: سيناريو 3: تحديث بيانات السوق وإبطال الكاش
    C->>L4: POST /api/market-snapshots/refresh (AdminOnly)
    L4->>L1: EvictByTagAsync("market")
    L4->>L3: WriteSyncAuditLogAsync(sync_audit_logs)
```
