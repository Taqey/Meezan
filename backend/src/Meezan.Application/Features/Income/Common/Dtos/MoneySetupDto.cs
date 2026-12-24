using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Income.Common.Dtos;

/// <param name="EssentialsEstimated">A guess: half of the income.</param>
/// <param name="EssentialsSpent">What is really spent, only when it is far from what the user said and they were not asked yet.</param>
public sealed record MoneySetupDto(
    decimal UsualIncome,
    decimal Essentials,
    decimal ExtrasLimit,
    IReadOnlyList<SetupStep> Pending,
    bool? EssentialsEstimated = null,
    bool? EssentialsTold = null,
    decimal? EssentialsSpent = null);
