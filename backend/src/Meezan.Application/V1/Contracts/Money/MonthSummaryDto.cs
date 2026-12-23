namespace Meezan.Application.V1.Contracts.Money;

public sealed record MonthSummaryDto(
    PeriodDto Period,
    decimal Received,
    decimal ExtraIncome,
    decimal FromSavings,
    decimal Essentials,
    decimal Extras,
    decimal Commitments,
    decimal MovedToSavings,
    decimal Left,
    bool IsClosed);
