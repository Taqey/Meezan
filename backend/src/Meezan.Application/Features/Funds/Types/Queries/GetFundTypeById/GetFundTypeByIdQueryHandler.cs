using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Types.Queries.GetFundTypeById;

public sealed class GetFundTypeByIdQueryHandler : IRequestHandler<GetFundTypeByIdQuery, ApiResponse<FundTypeDefinition>>
{
    private readonly IFundTypeDefinitionRepository _typeDefRepo;

    public GetFundTypeByIdQueryHandler(IFundTypeDefinitionRepository typeDefRepo)
    {
        _typeDefRepo = typeDefRepo;
    }

    public async Task<ApiResponse<FundTypeDefinition>> Handle(GetFundTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _typeDefRepo.GetByIdAsync(request.Id, cancellationToken);
        return entity is not null
            ? ApiResponse<FundTypeDefinition>.Success(entity)
            : ApiResponse<FundTypeDefinition>.NotFound("FundTypeDefinitionNotFound");
    }
}
