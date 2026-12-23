using Meezan.Domain.Money.Rules;

namespace Meezan.Application.V1.Contracts.Money;

public sealed record MoneySetupDto(
    decimal UsualIncome,
    decimal Essentials,
    decimal ExtrasLimit,
    IReadOnlyList<SetupStep> Pending,
    PaydayDto? Payday = null);
