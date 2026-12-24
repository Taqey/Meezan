using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Commitments.Common.Dtos;

public sealed record CommitmentDto(
    CommitmentType Type,
    decimal Amount,
    int EveryMonths,
    DateOnly NextDue,
    bool DueDayKnown,
    decimal AlreadyReserved,
    long Id,
    decimal MonthlyReserve,
    decimal ReservedSoFar,
    bool IsDueNow,
    bool IsPaidThisMonth,
    bool CanReceivePayout,
    string? Name = null,
    int? PaymentsLeft = null,
    decimal? YearlyRate = null,
    decimal? CashPrice = null,
    int? PaymentsTotal = null,
    bool? PaidThisMonth = null,
    GameyaBody? Gameya = null,
    decimal? EffectiveRate = null,
    decimal? EarlyPaymentSaving = null,
    decimal? OwedAfterPayout = null);
