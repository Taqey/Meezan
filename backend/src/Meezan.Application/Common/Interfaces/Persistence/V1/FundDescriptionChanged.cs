namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <summary>The description an admin wrote. The next import leaves it alone.</summary>
public sealed record FundDescriptionChanged(string Code, string? DescriptionAr, string? DescriptionEn) : OutboxEvent;
