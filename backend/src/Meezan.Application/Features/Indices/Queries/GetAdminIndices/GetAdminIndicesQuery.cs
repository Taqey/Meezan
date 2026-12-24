using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Indices.Queries.GetAdminIndices;

public sealed record GetAdminIndicesQuery : IRequest<ApiResponse<IReadOnlyList<AdminIndexDto>>>;
