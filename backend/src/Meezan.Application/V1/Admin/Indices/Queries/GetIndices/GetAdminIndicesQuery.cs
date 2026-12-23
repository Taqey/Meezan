using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Indices.Queries.GetIndices;

public sealed record GetAdminIndicesQuery : IRequest<ApiResponse<IReadOnlyList<AdminIndexDto>>>;
