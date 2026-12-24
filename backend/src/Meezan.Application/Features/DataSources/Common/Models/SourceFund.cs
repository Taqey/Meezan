namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="Price">Without a day: the source does not say which day it belongs to, so it only shows whether the answer is broken. Stored prices come from the dated history.</param>
/// <param name="Id">The source's own number, needed to ask it for more.</param>
public sealed record SourceFund(
    long Id, string Code, string NameAr, string? NameEn, string? Kind, string Currency, bool? IsShariah, bool IsActive, byte? RiskLevel, decimal? FeePct, string? Minimum, DateOnly? InceptionOn,
    string? ManagerCode, string? ManagerAr, string? ManagerEn, string? DescriptionAr, string? DescriptionEn, decimal? Price, decimal? Return1Y, decimal? Return3Y, decimal? Size);
