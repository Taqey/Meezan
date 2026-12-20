using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Indices.DTOs;

namespace Meezan.Application.Features.Indices.Queries.GetIndices;

public record GetIndicesQuery : IRequest<ApiResponse<List<IndexSummaryDto>>>;
