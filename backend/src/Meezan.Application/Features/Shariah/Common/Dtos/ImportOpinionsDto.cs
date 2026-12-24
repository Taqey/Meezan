namespace Meezan.Application.Features.Shariah.Common.Dtos;

/// <param name="VerdictsChanged">Stocks whose verdict is now different.</param>
public sealed record ImportOpinionsDto(int Saved, int Removed, int VerdictsChanged, IReadOnlyList<string> Unknown);
