using System.Globalization;
using System.Resources;

namespace Meezan.Application.V1.Admin.Common.Text;

/// <summary>Sentences of the admin API. AdminMessages.resx is Arabic and the default.</summary>
public static class AdminMessages
{
    private static readonly ResourceManager Resources = new(typeof(AdminMessages));

    public static string TickerRule => Get(nameof(TickerRule));
    public static string TickersRule => Get(nameof(TickersRule));
    public static string NameRule => Get(nameof(NameRule));
    public static string NumberRule => Get(nameof(NumberRule));
    public static string PercentRule => Get(nameof(PercentRule));
    public static string HighLowRule => Get(nameof(HighLowRule));
    public static string CurrencyRule => Get(nameof(CurrencyRule));
    public static string SectorUnknown => Get(nameof(SectorUnknown));
    public static string StockUnknown => Get(nameof(StockUnknown));
    public static string StocksUnknown => Get(nameof(StocksUnknown));
    public static string StockExists => Get(nameof(StockExists));
    public static string IndexUnknown => Get(nameof(IndexUnknown));
    public static string NotMember => Get(nameof(NotMember));
    public static string FileUnreadable => Get(nameof(FileUnreadable));
    public static string FileEmpty => Get(nameof(FileEmpty));
    public static string PdfRule => Get(nameof(PdfRule));
    public static string SourceRule => Get(nameof(SourceRule));
    public static string BothLists => Get(nameof(BothLists));
    public static string GrowthRows => Get(nameof(GrowthRows));
    public static string SourceDown => Get(nameof(SourceDown));
    public static string JobUnknown => Get(nameof(JobUnknown));
    public static string ScheduleRule => Get(nameof(ScheduleRule));
    public static string JobStarted => Get(nameof(JobStarted));
    public static string JobRunning => Get(nameof(JobRunning));
    public static string JobsOff => Get(nameof(JobsOff));

    private static string Get(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
