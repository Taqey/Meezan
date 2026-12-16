using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record AdminShariahOpinionsResponse(
    string Ticker,
    IReadOnlyList<AdminShariahOpinionItem> Opinions);
