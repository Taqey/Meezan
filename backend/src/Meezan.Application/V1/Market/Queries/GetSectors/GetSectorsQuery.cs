using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetSectors;

public sealed record GetSectorsQuery : IRequest<ApiResponse<IReadOnlyList<SectorRowDto>>>;
