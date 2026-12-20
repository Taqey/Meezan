using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices.Market;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlHealth;

public sealed class GetNoSqlHealthQueryHandler
    : IRequestHandler<GetNoSqlHealthQuery, ApiResponse<NoSqlHealthDto>>
{
    private readonly INoSqlMarketReadService _readService;

    public GetNoSqlHealthQueryHandler(INoSqlMarketReadService readService)
    {
        _readService = readService;
    }

    public async Task<ApiResponse<NoSqlHealthDto>> Handle(
        GetNoSqlHealthQuery request,
        CancellationToken cancellationToken)
        => ApiResponse<NoSqlHealthDto>.Success(await _readService.GetHealthAsync(cancellationToken));
}
