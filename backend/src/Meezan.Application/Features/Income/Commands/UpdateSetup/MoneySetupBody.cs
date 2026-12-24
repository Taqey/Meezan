using Meezan.Application.Features.Income.Common.Dtos;

namespace Meezan.Application.Features.Income.Commands.UpdateSetup;

/// <summary>What usually comes in a month, for the plan. It is never shown as money in hand.</summary>
/// <param name="Essentials">Rent, food, bills, transport, without instalments.</param>
/// <param name="KeepEssentials">The user kept their number after seeing what is really spent.</param>
public sealed record MoneySetupBody(
    decimal? UsualIncome = null,
    decimal? Essentials = null,
    bool? KeepEssentials = null);
