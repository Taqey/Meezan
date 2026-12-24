using Meezan.Domain.Enums.Assistant;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Assistant.Common.Models;

/// <summary>What is stored for the investing part of the assistant.</summary>
/// <param name="Answers">The latest round, as JSON; "{}" before the first answer.</param>
public sealed record PlanFacts(
    string Answers,
    int BirthYear,
    decimal? MonthlyAmount,
    decimal LumpSum,
    InvestmentWay Way,
    IReadOnlyDictionary<AssetClass, decimal> Owned);
