namespace Meezan.Application.Features.DataSources.Common.Models;

/// <summary>What tells one fund from another.</summary>
/// <param name="Kind">The slug of its category, or null when nobody says.</param>
public sealed record FundIdentity(string Code, string NameAr, string? NameEn, string Currency, string? ManagerCode, bool? IsShariah, string? Kind);
