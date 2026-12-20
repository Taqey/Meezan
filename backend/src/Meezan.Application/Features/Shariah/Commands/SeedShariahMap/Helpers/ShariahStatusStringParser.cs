using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Shariah.Commands.SeedShariahMap.Helpers;

public static class ShariahStatusStringParser
{
    public static ShariahStatus ParseStatus(string? statusStr)
    {
        if (string.IsNullOrWhiteSpace(statusStr)) return ShariahStatus.Pending;

        var normalized = statusStr.Trim().ToLowerInvariant().Replace("-", "_").Replace(" ", "_");
        return normalized switch
        {
            "compliant" => ShariahStatus.Compliant,
            "non_compliant" => ShariahStatus.NonCompliant,
            "noncompliant" => ShariahStatus.NonCompliant,
            "blocked" => ShariahStatus.Blocked,
            _ => ShariahStatus.Pending
        };
    }
}
