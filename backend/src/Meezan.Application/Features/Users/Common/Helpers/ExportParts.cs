namespace Meezan.Application.Features.Users.Common.Helpers;

public static class ExportParts
{
    /// <summary>Everything when nothing is named; an unknown name makes the list empty, which the validator refuses.</summary>
    public static IReadOnlyList<ExportPart> Parse(string? parts)
    {
        if (string.IsNullOrWhiteSpace(parts)) return Enum.GetValues<ExportPart>();
        var names = parts.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return names.All(n => !int.TryParse(n, out _) && Enum.TryParse<ExportPart>(n, true, out _)) ? [.. names.Select(n => Enum.Parse<ExportPart>(n, true))] : [];
    }
}
