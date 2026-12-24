using Meezan.Application.Features.Income.Common.Dtos;

namespace Meezan.Application.Features.Income.Commands.UpdateSetup;

/// <summary>What usually comes in a month, for the plan. It is never shown as money in hand.</summary>
public sealed record MoneySetupBody(
    decimal? UsualIncome = null);
