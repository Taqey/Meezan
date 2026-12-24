namespace Meezan.Application.Features.Stocks.Common.Dtos;

/// <param name="Changed">Rows written.</param>
/// <param name="Unknown">Tickers we do not have, at most 50.</param>
public sealed record BulkResultDto(int Changed, IReadOnlyList<string> Unknown);
