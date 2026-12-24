using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Income.Common.Dtos;
using Meezan.Domain.Entities.Money;

namespace Meezan.Application.Features.Income.Commands.UpdateIncomeSources;

public sealed class UpdateIncomeSourcesCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateIncomeSourcesCommand, ApiResponse<IReadOnlyList<IncomeSourceDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<IncomeSourceDto>>> Handle(UpdateIncomeSourcesCommand request, CancellationToken cancellationToken)
    {
        var (userId, now) = (currentUser.RequiredId(), time.UtcNow());
        var existing = await work.Money.GetIncomeSourcesAsync(userId, cancellationToken);
        foreach (var source in existing.Where(s => request.Sources.All(i => i.Kind != s.Kind))) work.Money.Remove(source);

        foreach (var item in request.Sources)
        {
            var source = existing.FirstOrDefault(s => s.Kind == item.Kind);
            if (source is null) work.Money.Add(source = IncomeSource.Create(userId, item.Kind, now));
            source.SetUsualAmount(item.UsualAmount, now);
            if (item is { FromDay: { } from, ToDay: { } to }) source.SetPayday(from, to, now);
        }

        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IReadOnlyList<IncomeSourceDto>>.Success(request.Sources, Messages.Saved);
    }
}
