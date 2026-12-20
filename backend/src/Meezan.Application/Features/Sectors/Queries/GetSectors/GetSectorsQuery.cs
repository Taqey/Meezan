using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.DTOs;

namespace Meezan.Application.Features.Sectors.Queries.GetSectors;

/// <summary>
/// Returns all sectors that have at least one stock assigned,
/// sorted by stock count descending.
/// </summary>
public record GetSectorsQuery : IRequest<ApiResponse<List<SectorSummaryDto>>>;

