namespace Meezan.Infrastructure.Services.BackgroundServices;

/// <summary>
/// Cross-platform Cairo timezone resolver ("Africa/Cairo" on Linux/ICU, "Egypt Standard Time" on Windows)
/// so background services never crash or drift across hosting environments.
/// </summary>
public static class CairoTimeHelper
{
    public static readonly TimeZoneInfo TimeZone = Resolve();

    public static TimeZoneInfo Resolve()
    {
        foreach (var id in new[] { "Africa/Cairo", "Egypt Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }
        return TimeZoneInfo.Utc;
    }

    public static DateTime NowCairo(DateTime? utcNow = null) =>
        TimeZoneInfo.ConvertTimeFromUtc(utcNow ?? DateTime.UtcNow, TimeZone);

    public static DateOnly TodayCairoDate(DateTime? utcNow = null) =>
        DateOnly.FromDateTime(NowCairo(utcNow));
}
