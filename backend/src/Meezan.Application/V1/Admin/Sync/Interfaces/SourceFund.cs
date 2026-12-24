namespace Meezan.Application.V1.Admin.Sync.Interfaces;

/// <param name="Id">The source's own number, needed to ask it for more.</param>
public sealed record SourceFund(
    long Id, string Code, string NameAr, string? NameEn, string? Kind, string Currency, bool? IsShariah, bool IsActive, byte? RiskLevel, decimal? FeePct, string? Minimum, DateOnly? InceptionOn,
    string? ManagerCode, string? ManagerAr, string? ManagerEn, string? DescriptionAr, string? DescriptionEn, decimal? Price, DateOnly? PriceOn, decimal? ChangePct,
    decimal? Return1M, decimal? Return3M, decimal? Return6M, decimal? Return1Y, decimal? Return3Y, decimal? Score, decimal? Size);
