namespace Meezan.Application.Features.Funds.Common.Models;

public sealed record FundCategoryNode(string Slug, string? Parent, string Name, string? Note);
