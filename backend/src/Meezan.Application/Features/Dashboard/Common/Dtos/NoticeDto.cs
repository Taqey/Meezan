namespace Meezan.Application.Features.Dashboard.Common.Dtos;

/// <summary>The client writes the sentence from the code and its values.</summary>
public sealed record NoticeDto(
    NoticeCode Code,
    NoticeLink Link,
    string? Name = null,
    decimal? Amount = null,
    int? Days = null,
    DateOnly? On = null);
