using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Portfolio.Common.Dtos;
using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Portfolio.Commands.UpdatePicks;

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
