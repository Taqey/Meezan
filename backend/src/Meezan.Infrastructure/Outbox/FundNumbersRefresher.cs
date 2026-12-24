using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Domain.Services.Funds;
using Meezan.Infrastructure.Persistence.Sql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Outbox;

/// <summary>After new prices are stored, the fund's returns and rank are computed from the whole history again.</summary>
internal sealed class FundNumbersRefresher(IServiceScopeFactory scopes, IPriceSeriesReadService prices, TimeProvider time)
{
    public async Task RefreshAsync(string code, CancellationToken cancellationToken)
    {
        await using var scope = scopes.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<MeezanDbContext>();
        if (await context.Funds.Include(x => x.Performance).SingleOrDefaultAsync(x => x.Code == code, cancellationToken) is not { } fund) return;

        var points = await prices.ReadAsync(PriceSeriesKind.Fund, code, DateOnly.MinValue, DateOnly.MaxValue, cancellationToken);
        if (points.Count == 0) return;
        FundNumbers.Refresh(fund.Performance ??= new(), [.. points.Select(x => x.Day)], [.. points.Select(x => x.Price)], time.GetUtcNow().UtcDateTime, fund.InceptionOn);
        await context.SaveChangesAsync(cancellationToken);
    }
}
