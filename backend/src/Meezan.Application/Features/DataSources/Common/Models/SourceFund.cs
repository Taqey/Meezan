namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="Id">The source's own number.</param>
/// <param name="Price">Never without <paramref name="PriceOn"/> in our prices: a price with no day is not stored.</param>
/// <param name="PriceOn">The day the price is of.</param>
/// <param name="Page">The last part of its address.</param>
/// <param name="Country">Two letters. The source also lists funds of other countries.</param>
public sealed record SourceFund(
    long Id, string Code, string NameAr, string? NameEn, string? Kind, string Currency, bool? IsShariah, bool IsActive, byte? RiskLevel, decimal? FeePct, string? Minimum, DateOnly? InceptionOn,
    string? ManagerCode, string? ManagerAr, string? ManagerEn, string? DescriptionAr, string? DescriptionEn, decimal? Price, DateOnly? PriceOn, string? Page, decimal? Size, string? Country = null);
