using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Dashboard.Common.Dtos;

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
