using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Indices.Common.Dtos;

namespace Meezan.Application.Features.Indices.Queries.GetIndices;

public sealed record GetIndicesQuery : IRequest<ApiResponse<IReadOnlyList<IndexRowDto>>>;
