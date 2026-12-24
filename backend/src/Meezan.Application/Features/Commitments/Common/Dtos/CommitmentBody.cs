using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Commitments.Common.Dtos;

public sealed record CommitmentBody(
    CommitmentType Type,
    decimal Amount,
    int EveryMonths,
    DateOnly NextDue,
    bool DueDayKnown,
    decimal AlreadyReserved,
    string? Name = null,
    int? PaymentsLeft = null,
    decimal? YearlyRate = null,
    decimal? CashPrice = null,
    int? PaymentsTotal = null,
    bool? PaidThisMonth = null,
    GameyaBody? Gameya = null);
