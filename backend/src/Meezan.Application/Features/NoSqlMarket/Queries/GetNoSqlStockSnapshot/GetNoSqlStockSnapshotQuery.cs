using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.NoSqlMarket.Dtos;

namespace Meezan.Application.Features.NoSqlMarket.Queries.GetNoSqlStockSnapshot;

public sealed record GetNoSqlStockSnapshotQuery(string Ticker)
    : IRequest<ApiResponse<NoSqlStockSnapshotResultDto>>;
