using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Income.Common.Dtos;

/// <param name="EssentialsEstimated">True until there is about a month of records.</param>
public sealed record MoneySetupDto(
    decimal UsualIncome,
    decimal Essentials,
    decimal ExtrasLimit,
    IReadOnlyList<SetupStep> Pending,
    PaydayDto? Payday = null,
    bool? EssentialsEstimated = null);
