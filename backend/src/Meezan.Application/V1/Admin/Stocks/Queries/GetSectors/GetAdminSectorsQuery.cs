using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Queries.GetSectors;

public sealed record GetAdminSectorsQuery : IRequest<ApiResponse<IReadOnlyList<AdminSectorDto>>>;
