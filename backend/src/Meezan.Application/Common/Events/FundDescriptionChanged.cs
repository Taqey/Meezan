namespace Meezan.Application.Common.Events;

/// <summary>The description an admin wrote. The next import leaves it alone.</summary>
public sealed record FundDescriptionChanged(string Code, string? DescriptionAr, string? DescriptionEn) : OutboxEvent;
