using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Classification.Queries.GetClassificationBackup;

public sealed class GetClassificationBackupQueryHandler : IRequestHandler<GetClassificationBackupQuery, ApiResponse<List<FundClassificationBackup>>>
{
    private readonly IFundClassificationBackupRepository _repo;

    public GetClassificationBackupQueryHandler(IFundClassificationBackupRepository repo)
    {
        _repo = repo;
    }

    public async Task<ApiResponse<List<FundClassificationBackup>>> Handle(GetClassificationBackupQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<List<FundClassificationBackup>>.Success(await _repo.GetAllAsync(cancellationToken));
    }
}
