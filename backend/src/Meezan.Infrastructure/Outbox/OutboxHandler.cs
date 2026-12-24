using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Outbox;

/// <summary>Does what a message says. Running the same message twice leaves the same result.</summary>
internal sealed class OutboxHandler(IAppCache cache, IPriceSeriesWriter prices, IStockEventWriter events, FundNumbersRefresher funds, MeezanMongoContext mongo)
{
    public async Task HandleAsync(OutboxRow row, CancellationToken cancellationToken)
    {
        switch (OutboxSerializer.Read(row.Type, row.Payload))
        {
            case CacheTagsChanged change:
                foreach (var tag in change.Tags) await cache.RemoveByTagAsync(tag, cancellationToken);
                break;
            case PricesRecorded recorded:
                await prices.UpsertAsync(recorded.Kind, recorded.Code, recorded.Points, cancellationToken);
                if (recorded.Kind == PriceSeriesKind.Fund)
                {
                    await funds.RefreshAsync(recorded.Code, cancellationToken);
                    await cache.RemoveByTagAsync(CacheTags.Funds, cancellationToken);
                }

                await cache.RemoveByTagAsync(HistoryTag(recorded.Kind, recorded.Code), cancellationToken);
                break;
            case PricesReplaced replaced:
                await prices.ReplaceAsync(replaced.Kind, replaced.Code, replaced.Points, cancellationToken);
                await cache.RemoveByTagAsync(HistoryTag(replaced.Kind, replaced.Code), cancellationToken);
                break;
            case StockEventsRecorded recorded:
                await events.RecordAsync(recorded.Events, recorded.Checked, recorded.SeenAt, cancellationToken);
                foreach (var ticker in recorded.Events.Select(x => x.Ticker).Concat(recorded.Checked).Distinct()) await cache.RemoveByTagAsync(CacheTags.Stock(ticker), cancellationToken);
                break;
            case ShariahReportChanged report:
                await WriteReportAsync(report, cancellationToken);
                break;
            case FundDescriptionChanged change:
                await WriteDescriptionAsync(change, cancellationToken);
                break;
            case FundDetailsFetched details:
                await WriteDetailsAsync(details, cancellationToken);
                break;
            case FundsFound found:
                await WriteFoundFundsAsync(found, cancellationToken);
                break;
            case LessonSaved lesson:
                await WriteLessonAsync(lesson, cancellationToken);
                break;
            case LessonDeleted lesson:
                await mongo.Lessons.DeleteOneAsync(x => x.Id == lesson.Slug, cancellationToken);
                await cache.RemoveByTagAsync(CacheTags.Lessons, cancellationToken);
                break;
            case SyncRunRecorded run:
                await WriteRunAsync(row.Id, run, cancellationToken);
                break;
            case AuditRecorded audit:
                await WriteAuditAsync(row.Id, audit, cancellationToken);
                break;
        }
    }

    private static string HistoryTag(PriceSeriesKind kind, string code) => kind switch
    {
        PriceSeriesKind.Stock => CacheTags.Stock(code),
        PriceSeriesKind.Fund => CacheTags.Fund(code),
        PriceSeriesKind.Index => CacheTags.Indices,
        _ => CacheTags.Assumptions
    };

    /// <summary>Text that did not change stays the import's; emptied text goes back to it.</summary>
    private async Task WriteDescriptionAsync(FundDescriptionChanged change, CancellationToken cancellationToken)
    {
        var current = await mongo.FundDetails.Find(x => x.Id == change.Code).Project(x => new { x.DescriptionAr, x.DescriptionEn }).FirstOrDefaultAsync(cancellationToken);
        if (current?.DescriptionAr == change.DescriptionAr && current?.DescriptionEn == change.DescriptionEn) return;
        var update = Builders<FundDetailsDocument>.Update.Set(x => x.DescriptionAr, change.DescriptionAr).Set(x => x.DescriptionEn, change.DescriptionEn)
            .Set(x => x.IsWrittenByHand, change.DescriptionAr is not null || change.DescriptionEn is not null);
        await mongo.FundDetails.UpdateOneAsync(x => x.Id == change.Code, update, new UpdateOptions { IsUpsert = true }, cancellationToken);
        await cache.RemoveByTagAsync(CacheTags.Fund(change.Code), cancellationToken);
    }

    private async Task WriteDetailsAsync(FundDetailsFetched details, CancellationToken cancellationToken)
    {
        var (set, fund) = (Builders<FundDetailsDocument>.Update, details.Code);
        await mongo.FundDetails.UpdateOneAsync(x => x.Id == fund, set.Set(x => x.UpdatedAt, details.FetchedAt), new UpdateOptions { IsUpsert = true }, cancellationToken);
        if (details.DescriptionAr is not null) await mongo.FundDetails.UpdateOneAsync(x => x.Id == fund && !x.IsWrittenByHand, set.Set(x => x.DescriptionAr, details.DescriptionAr).Set(x => x.DescriptionEn, details.DescriptionEn), cancellationToken: cancellationToken);
        await cache.RemoveByTagAsync(CacheTags.Fund(fund), cancellationToken);
        await cache.RemoveByTagAsync(CacheTags.Funds, cancellationToken);
    }

    private Task WriteFoundFundsAsync(FundsFound found, CancellationToken cancellationToken) => found.Funds.Count == 0 ? Task.CompletedTask : mongo.SourceFunds.BulkWriteAsync(
        found.Funds.Select(x => new ReplaceOneModel<SourceFundDocument>(
            Builders<SourceFundDocument>.Filter.Eq(d => d.Id, x.Key),
            new SourceFundDocument { Id = x.Key, Code = x.Code, Name = x.Name, State = x.State.ToString(), OurCode = x.OurCode, Page = x.Page, UpdatedAt = found.At }) { IsUpsert = true }),
        cancellationToken: cancellationToken);

    private async Task WriteLessonAsync(LessonSaved lesson, CancellationToken cancellationToken)
    {
        var document = new LessonDocument
        {
            Id = lesson.Slug,
            Track = lesson.Track,
            TrackTitleAr = lesson.TrackTitleAr,
            TrackOrder = lesson.TrackOrder,
            SortOrder = lesson.SortOrder,
            TitleAr = lesson.TitleAr,
            TitleEn = lesson.TitleEn,
            SummaryAr = lesson.SummaryAr,
            BodyAr = lesson.BodyAr,
            BodyEn = lesson.BodyEn,
            VisualKey = lesson.VisualKey,
            ActionRoute = lesson.ActionRoute,
            ActionLabelAr = lesson.ActionLabelAr,
            IsPublished = lesson.IsPublished,
            UpdatedAt = lesson.UpdatedAt,
            Quiz = [.. lesson.Quiz.Select(q => new LessonQuestion { TextAr = q.TextAr, TextEn = q.TextEn, OptionsAr = [.. q.OptionsAr], OptionsEn = [.. q.OptionsEn], CorrectOption = q.CorrectOption })]
        };
        await mongo.Lessons.ReplaceOneAsync(x => x.Id == document.Id, document, new ReplaceOptions { IsUpsert = true }, cancellationToken);
        await cache.RemoveByTagAsync(CacheTags.Lessons, cancellationToken);
    }

    private Task WriteRunAsync(long id, SyncRunRecorded run, CancellationToken cancellationToken)
    {
        var document = new SyncRunDocument
        {
            Id = $"outbox:{id}",
            Source = run.Source,
            StartedAt = run.StartedAt,
            FinishedAt = run.FinishedAt,
            Succeeded = run.Succeeded,
            Counts = new() { [SyncRunDocument.Updated] = run.Updated, [SyncRunDocument.Skipped] = run.Skipped },
            Rejected = [.. run.Notes]
        };
        return mongo.SyncRuns.ReplaceOneAsync(x => x.Id == document.Id, document, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }

    private Task WriteReportAsync(ShariahReportChanged report, CancellationToken cancellationToken)
    {
        var document = new ShariahReportDocument
        {
            Id = $"{report.Ticker}:{report.On:yyyy-MM-dd}",
            Ticker = report.Ticker,
            On = report.On.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            Standards = [.. report.Standards.Select(ToDocument)]
        };
        return mongo.ShariahReports.ReplaceOneAsync(x => x.Id == document.Id, document, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }

    private static ShariahStandardResult ToDocument(ShariahStandardLine line) => new()
    {
        Key = line.Key,
        Result = line.Result,
        MaxIncome = (double?)line.MaxIncome,
        MaxDebt = (double?)line.MaxDebt,
        Ratios = [Ratio("prohibitedRevenue", line.Income, line.MaxIncome), Ratio("debt", line.Debt, line.MaxDebt)]
    };

    private static ShariahRatio Ratio(string key, decimal? value, decimal? max) => new()
    {
        Key = key,
        Value = (double?)value,
        Max = (double?)max,
        Outcome = value is null || max is null ? "skipped" : value <= max ? "pass" : "fail"
    };

    private Task WriteAuditAsync(long id, AuditRecorded audit, CancellationToken cancellationToken)
    {
        var document = new AuditLogDocument
        {
            Id = $"outbox:{id}",
            Entity = audit.Entity,
            EntityId = audit.EntityId,
            ChangedBy = audit.ChangedBy,
            Before = audit.Before,
            After = audit.After,
            ChangedAt = audit.ChangedAt
        };
        return mongo.AuditLogs.ReplaceOneAsync(x => x.Id == document.Id, document, new ReplaceOptions { IsUpsert = true }, cancellationToken);
    }
}
