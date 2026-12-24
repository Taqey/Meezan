using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Dashboard.Common.Dtos;

/// <param name="FromSavings">Not income: from savings, the emergency fund or borrowed.</param>
public sealed record MonthSummaryDto(
    PeriodDto Period,
    decimal Received,
    decimal ExtraIncome,
    decimal FromSavings,
    decimal Essentials,
    decimal Extras,
    decimal Commitments,
    decimal MovedToSavings,
    decimal MovedToEmergency,
    decimal Left,
    bool IsClosed);
