using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Models;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Budget;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Common.Money;

/// <summary>What the commands on money share.</summary>
public static class MoneyWrites
{
    /// <summary>The month as saved so far, so call it before the change and again after SaveChanges.</summary>
    public static async Task<MoneyPicture> GetPictureAsync(this IMoneyRepository money, string userId, DateOnly today, CancellationToken cancellationToken) =>
        MoneyPicture.From(await money.GetFactsAsync(userId, today, cancellationToken));

    /// <summary>The balance after the write, with a warning only when this write crossed a line.</summary>
    public static MoneyWriteResultDto Result(MoneyPicture before, MoneyPicture after, long? id = null)
    {
        var warning = before.Period.Start == after.Period.Start ? LimitWarning.Check(before.LimitsInput, after.LimitsInput) : null;
        return new(after.InHand, id, warning is null ? null : new(warning.Code, warning.Over, warning.SavingsExpected, warning.SavingsTarget));
    }

    /// <summary>The emergency fund's own balance, made on the first use.</summary>
    public static async Task<EmergencyAccount> GetEmergencyAccountAsync(this ISavingsRepository savings, string userId, DateTime now, CancellationToken cancellationToken)
    {
        if (await savings.GetEmergencyAsync(userId, cancellationToken) is { } existing) return existing;
        var fund = EmergencyAccount.Create(userId, now);
        savings.Add(fund);
        return fund;
    }

    /// <summary>Money moved to savings goes to the first cash account, made on the first use.</summary>
    public static async Task<SavingsAccount> GetCashAccountAsync(this ISavingsRepository savings, string userId, DateTime now, CancellationToken cancellationToken)
    {
        if ((await savings.GetActiveAsync(userId, cancellationToken)).FirstOrDefault(a => a.Kind == SavingsKind.Cash) is { } existing) return existing;
        var account = SavingsAccount.Create(userId, SavingsKind.Cash, 0, null, null, isMoneyMarket: false, now);
        savings.Add(account);
        return account;
    }
}
