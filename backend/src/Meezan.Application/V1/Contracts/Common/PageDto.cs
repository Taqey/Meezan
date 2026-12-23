namespace Meezan.Application.V1.Contracts.Common;

public sealed record PageDto<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalItems);
