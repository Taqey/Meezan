namespace Meezan.Application.Features.Funds.Details.Queries.GetAdminFundById;

using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public class GetAdminFundByIdQueryHandler : IRequestHandler<GetAdminFundByIdQuery, ApiResponse<Fund?>>
{
    private readonly IFundRepository _fundRepo;

    public GetAdminFundByIdQueryHandler(IFundRepository fundRepo)
    {
        _fundRepo = fundRepo;
    }

    public async Task<ApiResponse<Fund?>> Handle(GetAdminFundByIdQuery request, CancellationToken cancellationToken)
    {
        return ApiResponse<Fund?>.Success(await _fundRepo.GetByIdAsync(request.Id, cancellationToken));
    }
}
