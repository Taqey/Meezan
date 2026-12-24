using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Domain.Entities.Funds;

namespace Meezan.Application.Features.DataSources.Commands.AddFunds;

public sealed class AddFundsCommandHandler(IUnitOfWork work, IFundSource source, ICurrentUser user, TimeProvider time) : IRequestHandler<AddFundsCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(AddFundsCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.AddedFunds, time.UtcNow());
        var found = (await source.GetFundsAsync(cancellationToken)).ToDictionary(f => f.Code, StringComparer.OrdinalIgnoreCase);
        var managers = (await work.Funds.GetManagersAsync(cancellationToken)).ToDictionary(m => m.Code, StringComparer.OrdinalIgnoreCase);
        var categories = await work.Funds.GetCategoriesAsync(cancellationToken);
        var indices = await work.Indices.GetAllAsync(cancellationToken);
        var ours = (await work.Funds.GetAllWithManagersAsync(cancellationToken)).Select(x => FoundFundsCheck.ToIdentity(x, categories)).ToList();
        foreach (var code in found.Count == 0 ? [] : request.Codes.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!found.TryGetValue(code, out var from))
            {
                tally.Skip($"{code}: not at the source.");
                continue;
            }

            if (ours.Any(x => x.Code.Equals(from.Code, StringComparison.OrdinalIgnoreCase)))
            {
                tally.Skip($"{from.Code}: it is already ours.");
                continue;
            }

            if (from.ManagerCode is not { } managerCode || from.Code.Length > 16)
            {
                tally.Skip($"{from.Code}: no company or a code that is too long.");
                continue;
            }

            var match = new FundMatcher(ours).Closest(FoundFundsCheck.ToIdentity(from));
            if (match is { IsSame: true } && !request.EvenIfSame)
            {
                tally.Skip(FoundFundsCheck.Describe(from, match));
                continue;
            }

            if (!managers.TryGetValue(managerCode, out var manager))
            {
                work.Funds.Add(manager = managers[managerCode] = new AssetManager { Code = managerCode, NameAr = from.ManagerAr ?? managerCode, NameEn = from.ManagerEn ?? managerCode });
            }

            var fund = new Fund { Code = from.Code, OfficialNameAr = from.NameAr, AssetManager = manager, IsShariah = from.IsShariah == true, IsActive = from.IsActive };
            var history = FundHistory.Clean(await source.GetHistoryAsync(from.Id, onlyRecent: false, cancellationToken), time.CairoToday(), from.Price, from.Kind, tally.Note);
            if (history.Count > 0) fund.Performance = new() { Price = history[^1].Price, PriceOn = history[^1].Day, UpdatedAt = time.UtcNow() };
            else tally.Note($"{fund.Code}: REVIEW, it came without a price that has a date.");
            FundUpdate.ApplyDetails(fund, from);
            FundUpdate.ApplyCategory(fund, from, categories, indices, time.UtcNow());
            work.Funds.Add(fund);
            if (history.Count > 0) work.Enqueue(new PricesRecorded(PriceSeriesKind.Fund, fund.Code, history));
            work.Enqueue(new FundDetailsFetched(fund.Code, from.DescriptionAr, from.DescriptionEn, time.UtcNow()));
            work.Enqueue(new FundsFound([FoundFundsCheck.ToFound(from, FoundFundState.Ours, fund.Code)], time.UtcNow()));
            ours.Add(FoundFundsCheck.ToIdentity(fund, categories));
            tally.Updated.Add(fund.Code);
            await work.SaveChangesAsync(cancellationToken);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.AddedFunds, null, tally.ToResult(), CacheTags.Funds);
        work.Enqueue(tally.ToRun(time.UtcNow(), found.Count > 0));
        await work.SaveChangesAsync(cancellationToken);
        return found.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
