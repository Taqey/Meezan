namespace Meezan.Application.Common.Models;

public sealed record PageDto<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalItems);
