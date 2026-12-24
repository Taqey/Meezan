using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.RefreshFundDetails;

public sealed class RefreshFundDetailsCommandHandler(IUnitOfWork work, IFundSource source, ICurrentUser user, TimeProvider time) : IRequestHandler<RefreshFundDetailsCommand, ApiResponse<SyncResultDto>>
{
    public async Task<ApiResponse<SyncResultDto>> Handle(RefreshFundDetailsCommand request, CancellationToken cancellationToken)
    {
        var tally = new SyncTally(SyncNames.FundDetails, time.UtcNow());
        var funds = await work.Funds.GetManyWithNumbersAsync(request.Codes, cancellationToken);
        if (funds.Count == 0) return ApiResponse<SyncResultDto>.NotFound(Messages.FundUnknown);

        var found = (await source.GetFundsAsync(cancellationToken)).ToDictionary(f => f.Code, StringComparer.OrdinalIgnoreCase);
        var categories = await work.Funds.GetCategoriesAsync(cancellationToken);
        var indices = await work.Indices.GetAllAsync(cancellationToken);
        foreach (var fund in funds.Where(f => found.ContainsKey(f.Code)))
        {
            var (from, now) = (found[fund.Code], time.UtcNow());
            var (analysis, similar) = (await source.GetAnalysisAsync(from.Id, cancellationToken), await source.GetSimilarAsync(from.Id, cancellationToken));
            FundUpdate.ApplyDetails(fund, from);
            FundUpdate.ApplyCategory(fund, from, categories, indices, now);
            if (analysis is not null) FundUpdate.ApplyAnalysis(fund, analysis);
            foreach (var difference in FundUpdate.Differences(fund, from)) tally.Note(difference);
            work.Enqueue(new FundDetailsFetched(fund.Code, from.DescriptionAr, from.DescriptionEn, analysis?.Scores, similar, now));
            tally.Updated.Add(fund.Code);
            await work.SaveChangesAsync(cancellationToken);
        }

        foreach (var fund in funds.Where(f => !found.ContainsKey(f.Code))) tally.Skip($"{fund.Code}: not at the source.");
        if (tally.Updated.Count > 0) work.RecordChange(user, time.UtcNow(), AuditEntities.Sync, SyncNames.FundDetails, null, tally.ToResult(), FundTags.For(tally.Updated));
        work.Enqueue(tally.ToRun(time.UtcNow()));
        await work.SaveChangesAsync(cancellationToken);
        return tally.Updated.Count > 0 ? ApiResponse<SyncResultDto>.Success(tally.ToResult(), Messages.Saved) : ApiResponse<SyncResultDto>.Failure(AdminMessages.SourceDown);
    }
}
