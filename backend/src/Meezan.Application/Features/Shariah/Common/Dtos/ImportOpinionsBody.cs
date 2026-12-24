namespace Meezan.Application.Features.Shariah.Common.Dtos;

/// <summary>A source's published list. Stocks missing from it lose that source's opinion.</summary>
public sealed record ImportOpinionsBody(DateOnly ReportedOn, IReadOnlyList<string> Compliant, IReadOnlyList<string> NonCompliant);
