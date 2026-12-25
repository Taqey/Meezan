using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Platform;
using System.Globalization;

namespace Meezan.Application.Features.Settings.Commands.UpdateGold;

public sealed class UpdateGoldCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateGoldCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateGoldCommand request, CancellationToken cancellationToken)
    {
        var (body, now) = (request.Body, time.UtcNow());
        var quote = await work.System.GetGoldAsync((byte)request.Karat, cancellationToken);
        var before = quote is null ? null : new { quote.PricePerGram, quote.BuyPerGram, quote.PricedOn, quote.Source };
        if (quote is null) work.System.Add(quote = new GoldQuote { Karat = (byte)request.Karat, Source = body.Source });
        (quote.PricePerGram, quote.BuyPerGram, quote.PricedAt, quote.PricedOn, quote.Source, quote.UpdatedAt) = (body.PricePerGram, body.BuyPerGram, null, body.PricedOn, body.Source.Trim(), now);
        work.RecordChange(currentUser, now, AuditEntities.GoldPrice, request.Karat.ToString(CultureInfo.InvariantCulture), before, body, CacheTags.Assumptions);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
