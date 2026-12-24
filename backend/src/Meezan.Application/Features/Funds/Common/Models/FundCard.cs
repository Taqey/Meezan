using System.Globalization;

namespace Meezan.Application.Features.Funds.Common.Models;

/// <param name="Category">The slug of the leaf the fund sits in.</param>
/// <param name="Score">FairScore: ranks recommendations.</param>
public sealed record FundCard(
    string Code,
    string NameAr,
    string NameEn,
    string? Logo,
    string Category,
    bool IsShariah,
    bool TracksIndex,
    decimal? Return1Y,
    decimal? Return3Y,
    decimal? MaxDrawdown,
    decimal? Fee,
    decimal? Size,
    decimal? Score)
{
    public string Name => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? NameEn : NameAr;
}
