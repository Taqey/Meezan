using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlFundHistory;

public sealed record GetNoSqlFundHistoryQuery(string Slug, string Range)
    : IRequest<ApiResponse<NoSqlFundHistoryDto>>;
