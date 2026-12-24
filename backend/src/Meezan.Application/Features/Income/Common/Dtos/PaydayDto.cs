namespace Meezan.Application.Features.Income.Common.Dtos;

/// <summary>The days a salary usually arrives.</summary>
public sealed record PaydayDto(int FromDay, int ToDay);
