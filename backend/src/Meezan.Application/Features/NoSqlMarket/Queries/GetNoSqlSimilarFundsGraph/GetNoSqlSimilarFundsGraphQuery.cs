using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlSimilarFundsGraph;

public sealed record GetNoSqlSimilarFundsGraphQuery(string Slug, int Depth)
    : IRequest<ApiResponse<NoSqlSimilarFundsGraphDto>>;
