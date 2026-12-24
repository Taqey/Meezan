using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Queries.GetSectors;

public sealed record GetSectorsQuery : IRequest<ApiResponse<IReadOnlyList<SectorRowDto>>>;
