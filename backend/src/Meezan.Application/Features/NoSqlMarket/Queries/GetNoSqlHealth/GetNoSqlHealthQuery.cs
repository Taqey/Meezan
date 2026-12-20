using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlHealth;

public sealed record GetNoSqlHealthQuery : IRequest<ApiResponse<NoSqlHealthDto>>;
