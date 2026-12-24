using Meezan.Domain.Entities.Platform;
using Meezan.Application.Common;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class JobTiming
{
    /// <summary>A run missed because the server was down still happens within this time.</summary>
    private const int CatchUpMinutes = 6 * 60;

    /// <summary>True when a planned time has passed since the last run and since the settings changed.</summary>
    public static bool IsDue(JobSetting job, DateTime utcNow)
    {
        if (!job.IsEnabled || CronSchedule.TryParse(job.Schedule) is not { } schedule) return false;
        var minute = utcNow.AddTicks(-(utcNow.Ticks % TimeSpan.TicksPerMinute));
        for (var back = 0; back <= CatchUpMinutes; back++)
        {
            var planned = minute.AddMinutes(-back);
            if (planned <= job.LastRunAt || planned <= job.UpdatedAt.AddMinutes(-1)) return false;
            if (schedule.Matches(CairoTime.At(planned))) return true;
        }

        return false;
    }
}
