namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>The five usual cron fields: minute, hour, day of month, month, day of week (0 is Sunday). Lists, ranges and steps are allowed.</summary>
public sealed class CronSchedule
{
    private static readonly (int From, int To)[] Limits = [(0, 59), (0, 23), (1, 31), (1, 12), (0, 6)];
    private readonly HashSet<int>[] _allowed;

    private CronSchedule(HashSet<int>[] allowed) => _allowed = allowed;

    public static CronSchedule? TryParse(string? text)
    {
        var parts = text?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];
        if (parts.Length != Limits.Length) return null;
        var allowed = parts.Zip(Limits, (part, limit) => ParseField(part, limit.From, limit.To)).OfType<HashSet<int>>().ToArray();
        return allowed.Length == Limits.Length ? new CronSchedule(allowed) : null;
    }

    /// <summary>All five fields must match, the day of month and the day of week too.</summary>
    public bool Matches(DateTime local) =>
        _allowed[0].Contains(local.Minute) && _allowed[1].Contains(local.Hour) && _allowed[2].Contains(local.Day) && _allowed[3].Contains(local.Month) && _allowed[4].Contains((int)local.DayOfWeek);

    private static HashSet<int>? ParseField(string field, int from, int to)
    {
        var values = new HashSet<int>();
        foreach (var item in field.Split(','))
        {
            var pieces = item.Split('/');
            if (pieces.Length > 2 || ParseRange(pieces[0], from, to) is not { } range) return null;
            var step = 1;
            if (pieces.Length == 2 && (!int.TryParse(pieces[1], out step) || step < 1)) return null;
            for (var value = range.From; value <= range.To; value += step) values.Add(value);
        }

        return values;
    }

    private static (int From, int To)? ParseRange(string text, int from, int to)
    {
        if (text == "*") return (from, to);
        var ends = text.Split('-');
        if (ends.Length > 2 || !int.TryParse(ends[0], out var first) || !int.TryParse(ends[^1], out var last)) return null;
        return first >= from && last <= to && first <= last ? (first, last) : null;
    }
}
