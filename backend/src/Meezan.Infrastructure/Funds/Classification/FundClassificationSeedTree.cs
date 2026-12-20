namespace Meezan.Infrastructure.Funds.Classification;

internal static class FundClassificationSeedTree
{
    public const string UnclassifiedSlug = "equity-unclassified";
    public const string SilverSlug = "silver";

    public static readonly IReadOnlyList<SeedNode> Nodes = new List<SeedNode>
    {
        // Level 0 — top-level types (order mirrors FundTypeDefinitions seed)
        new("equity", "صندوق أسهم", "Equity Fund", 0, null, 1, true, true, "نوع صندوق الأسهم", "Equity Fund Type", ""),
        new("fixed_income", "صندوق دخل ثابت", "Fixed Income Fund", 0, null, 2, true, false, "التصنيف الفرعي", "Sub classification", ""),
        new("fixed_income_usd", "صندوق دخل ثابت بالدولار", "USD Fixed Income Fund", 0, null, 3, true, false, "التصنيف الفرعي", "Sub classification", ""),
        new("balanced", "صندوق متوازن", "Balanced Fund", 0, null, 4, true, false, "التصنيف الفرعي", "Sub classification", ""),
        new("money_market", "صندوق سوق نقدي", "Money Market Fund", 0, null, 5, true, false, "التصنيف الفرعي", "Sub classification", ""),
        new("gold", "صندوق ذهب", "Gold Fund", 0, null, 6, true, false, "التصنيف الفرعي", "Sub classification", ""),
        new(SilverSlug, "صندوق فضة", "Silver Fund", 0, null, 7, true, false, "التصنيف الفرعي", "Sub classification", ""),
        new("capital_preservation", "صندوق الحفاظ على رأس المال", "Capital Preservation Fund", 0, null, 8, true, false, "التصنيف الفرعي", "Sub classification", ""),
        // Level 1 — equity children
        new("sector", "صندوق قطاع", "Sector Fund", 1, "equity", 1, true, true, "القطاع", "Sector", ""),
        new("index", "صندوق مؤشر", "Index Fund", 1, "equity", 2, true, true, "المؤشر", "Index", ""),
        new("active", "صندوق نشط", "Active Fund", 1, "equity", 3, true, false, "التصنيف الفرعي", "Sub classification", ""),
        new(UnclassifiedSlug, "غير محدد", "Unclassified", 1, "equity", 99, false, false, "التصنيف الفرعي", "Sub classification", ""),
        // Level 2 — index children
        new("index-egx30", "يتبع مؤشر EGX30", "Tracks EGX30", 2, "index", 1, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["egx30","egx 30","egx-30","egx_30","إيجي إكس 30","ايجي اكس 30"],"field":"name"}"""),
        new("index-egx33", "يتبع مؤشر EGX33", "Tracks EGX33", 2, "index", 2, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["egx33","egx 33","egx-33","egx_33","إيجي إكس 33","ايجي اكس 33"],"field":"name"}"""),
        new("index-egx70", "يتبع مؤشر EGX70", "Tracks EGX70", 2, "index", 3, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["egx70","egx 70","egx-70","egx_70","إيجي إكس 70","ايجي اكس 70"],"field":"name"}"""),
        new("index-egx100", "يتبع مؤشر EGX100", "Tracks EGX100", 2, "index", 4, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["egx100","egx 100","egx-100","egx_100","إيجي إكس 100","ايجي اكس 100"],"field":"name"}"""),
        new("tracks-egx35", "يتبع مؤشر EGX35", "Tracks EGX35", 2, "index", 5, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["egx35","egx 35","egx-35","egx_35","egx35-lv","egx 35 lv","إيجي إكس 35","ايجي اكس 35"],"field":"name"}"""),
        // Level 2 — sector children
        new("sector-financial", "قطاع مالي", "Financial Sector", 2, "sector", 1, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["المالي","البنوك","financial","banks","bank"],"field":"name"}"""),
        new("sector-real-estate", "قطاع عقاري", "Real Estate Sector", 2, "sector", 2, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["العقاري","عقارات","عقاري","real estate"],"field":"name"}"""),
        new("sector-consumer", "قطاع استهلاكي", "Consumer Sector", 2, "sector", 3, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["الاستهلاكي","استهلاكي","consumer"],"field":"name"}"""),
        new("sector-industrial", "قطاع صناعي", "Industrial Sector", 2, "sector", 4, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["الصناعي","صناعي","industrial"],"field":"name"}"""),
        new("sector-technology", "قطاع تكنولوجي", "Technology Sector", 2, "sector", 5, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["التكنولوجيا","تكنولوجي","تقنية","technology","tech"],"field":"name"}"""),
        new("sector-ipo", "قطاع الاكتتابات الأولية", "IPO Sector", 2, "sector", 6, true, false, "التصنيف الفرعي", "Sub classification",
            """{"keywords":["الاكتتابات","اكتتاب","ipo"],"field":"name"}"""),
    };
}
