namespace Meezan.Application.Features.Commitments.Common.Dtos;

public sealed record GameyaBody(
    DateOnly StartMonth,
    decimal Payout,
    DateOnly PayoutMonth);
