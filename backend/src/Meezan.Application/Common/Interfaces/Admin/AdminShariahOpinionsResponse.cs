namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record AdminShariahOpinionsResponse(
    string Ticker,
    IReadOnlyList<AdminShariahOpinionItem> Opinions);
