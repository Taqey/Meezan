using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Services.Gold;

namespace Meezan.Application.Features.Savings.Common.Helpers;

public static class GoldByWeight
{
    public static async Task<decimal?> GetBuyPriceAsync(this IUnitOfWork work, CancellationToken cancellationToken) =>
        (await work.System.GetGoldAsync(GoldPrices.Base, cancellationToken))?.BuyPerGram;

    /// <summary>The user's account with gold by weight at its value of now.</summary>
    public static async Task<SavingsAccount?> GetSavingsAtPriceAsync(this IUnitOfWork work, string userId, long id, CancellationToken cancellationToken)
    {
        if (await work.Savings.GetAsync(userId, id, cancellationToken) is not { } account) return null;
        if (account.Grams is not null) account.Reprice(await work.GetBuyPriceAsync(cancellationToken));
        return account;
    }

    /// <summary>False when the gold is by weight and no price is known to value it.</summary>
    public static async Task<bool> TrySetGoldAsync(this IUnitOfWork work, SavingsAccount account, SavingsBody body, CancellationToken cancellationToken)
    {
        account.SetGold(body.Grams, (byte?)body.Karat, body.IsForWearing == true);
        if (body.Grams is null) return true;
        if (await work.GetBuyPriceAsync(cancellationToken) is not { } buy) return false;
        account.Reprice(buy);
        return true;
    }
}
