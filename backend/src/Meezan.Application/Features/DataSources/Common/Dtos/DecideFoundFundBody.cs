namespace Meezan.Application.Features.DataSources.Common.Dtos;

/// <param name="SameAs">Our code when it is one of ours. Without it the fund is not wanted.</param>
public sealed record DecideFoundFundBody(string? SameAs = null);
