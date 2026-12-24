using Meezan.Domain.Money.Rules;

namespace Meezan.Application.Features.Income.Common.Dtos;

public sealed record MoneySetupDto(
    decimal UsualIncome,
    decimal Essentials,
    decimal ExtrasLimit,
    IReadOnlyList<SetupStep> Pending,
    PaydayDto? Payday = null);
