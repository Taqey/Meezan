using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Funds.Commands.EvictFundCache;

public sealed class EvictFundCacheCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<EvictFundCacheCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(EvictFundCacheCommand request, CancellationToken cancellationToken)
    {
        var codes = await work.Funds.GetAllCodesAsync(cancellationToken);
        work.RecordChange(currentUser, time.UtcNow(), AuditEntities.Sync, "fund-cache", null, new { Evicted = codes.Count }, FundTags.For(codes));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Done);
    }
}
