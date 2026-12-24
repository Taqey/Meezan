using System.Globalization;
using MediatR;
using Meezan.Application.Common.Interfaces.Caching.V1;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Reference.Commands.UpdateGold;

public sealed class UpdateGoldCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateGoldCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateGoldCommand request, CancellationToken cancellationToken)
    {
        var (body, now) = (request.Body, time.UtcNow());
        var quote = await work.System.GetGoldAsync((byte)request.Karat, cancellationToken);
        var before = quote is null ? null : new { quote.PricePerGram, quote.PricedOn, quote.Source };
        if (quote is null) work.System.Add(quote = new GoldQuote { Karat = (byte)request.Karat, Source = body.Source });
        (quote.PricePerGram, quote.PricedOn, quote.Source, quote.UpdatedAt) = (body.PricePerGram, body.PricedOn, body.Source.Trim(), now);
        work.RecordChange(currentUser, now, AuditEntities.GoldPrice, request.Karat.ToString(CultureInfo.InvariantCulture), before, body, CacheTags.Assumptions);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
