namespace Meezan.Application.Features.DataSources.Common.Dtos;

/// <param name="EvenIfSame">Also add those that are probably one of ours under another name.</param>
public sealed record AddFundsBody(IReadOnlyList<string> Codes, bool EvenIfSame = false);
