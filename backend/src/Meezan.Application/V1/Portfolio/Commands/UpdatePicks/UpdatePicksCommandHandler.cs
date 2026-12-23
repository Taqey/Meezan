using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Portfolio.Commands.UpdatePicks;

public sealed class UpdatePicksCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdatePicksCommand, ApiResponse<PicksDto>>
{
    public async Task<ApiResponse<PicksDto>> Handle(UpdatePicksCommand request, CancellationToken cancellationToken)
    {
        var (userId, now) = (currentUser.RequiredId(), time.UtcNow());
        var wanted = request.Tickers.Select(t => t.ToUpperInvariant()).Distinct().ToList();
        var ids = await work.Stocks.FindIdsAsync(wanted, cancellationToken);
        if (ids.Count < wanted.Count) return ApiResponse<PicksDto>.Failure(Messages.StockUnknown);

        var existing = await work.Assistant.GetPicksAsync(userId, cancellationToken);
        foreach (var pick in existing.Where(p => !ids.Values.Contains(p.StockId))) work.Assistant.Remove(pick);
        foreach (var id in ids.Values.Where(id => existing.All(p => p.StockId != id))) work.Assistant.Add(new PortfolioPick { UserId = userId, StockId = id, AddedAt = now });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<PicksDto>.Success(new(wanted), Messages.Saved);
    }
}
