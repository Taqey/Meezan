using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Exceptions;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Funds;

namespace Meezan.Application.Features.DataSources.Commands.AddFunds;

public sealed class AddFundsCommandHandler(IUnitOfWork work, IFundSource source, IFoundFunds known, IPriceGaps gaps, ICurrentUser user, TimeProvider time) : IRequestHandler<AddFundsCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(AddFundsCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.AddedFunds, time.UtcNow());
        var pages = (await known.GetAsync(cancellationToken)).Where(x => x.State != FoundFundState.Ours).ToLookup(x => x.Code, x => x.Page, StringComparer.OrdinalIgnoreCase);
        var managers = (await work.Funds.GetManagersAsync(cancellationToken)).ToDictionary(m => m.Code, StringComparer.OrdinalIgnoreCase);
        var categories = await work.Funds.GetCategoriesAsync(cancellationToken);
        var indices = await work.Indices.GetAllAsync(cancellationToken);
        var ours = (await work.Funds.GetAllWithManagersAsync(cancellationToken)).Select(x => FoundFundsCheck.ToIdentity(x, categories)).ToList();
        var refused = false;
        foreach (var code in request.Codes.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (ours.Any(x => x.Code.Equals(code, StringComparison.OrdinalIgnoreCase)))
            {
                tally.Skip($"{code}: it is already ours.");
                continue;
            }

            if (pages[code].FirstOrDefault() is not { } page)
            {
                tally.Skip($"{code}: the check for new funds has not reported it.");
                continue;
            }

            SourceFund? from;
            try
            {
                from = await source.GetAsync(page, cancellationToken);
            }
            catch (SourceRefusedException refusal)
            {
                refused = true;
                tally.Note($"REVIEW: {refusal.Message} The rest was not asked.");
                break;
            }

            if (from is null)
            {
                tally.Skip($"{code}: its page gave nothing.");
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
            var day = await FundUpdate.NewDayAsync(fund, from, time.CairoToday(), gaps, tally.Note, tally.Note, cancellationToken);
            if (day is { } first) fund.Performance = new() { Price = first.Price, PriceOn = first.Day, UpdatedAt = time.UtcNow() };
            FundUpdate.ApplyDetails(fund, from);
            FundUpdate.ApplyCategory(fund, from, categories, indices, time.UtcNow());
            work.Funds.Add(fund);
            if (day is { } price) work.Enqueue(new PricesRecorded(PriceSeriesKind.Fund, fund.Code, [price]));
            work.Enqueue(new FundDetailsFetched(fund.Code, from.DescriptionAr, from.DescriptionEn, time.UtcNow()));
            work.Enqueue(new FundsFound([FoundFundsCheck.ToFound(from, FoundFundState.Ours, fund.Code)], time.UtcNow()));
            ours.Add(FoundFundsCheck.ToIdentity(fund, categories));
            tally.Updated.Add(fund.Code);
            await work.SaveChangesAsync(cancellationToken);
        }

        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.AddedFunds, null, tally.ToResult(), CacheTags.Funds);
        work.Enqueue(tally.ToRun(time.UtcNow(), !refused));
        await work.SaveChangesAsync(cancellationToken);
        return !refused ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
