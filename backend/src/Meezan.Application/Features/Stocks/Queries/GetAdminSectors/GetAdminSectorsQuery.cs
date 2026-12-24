using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Stocks.Queries.GetAdminSectors;

public sealed record GetAdminSectorsQuery : IRequest<ApiResponse<IReadOnlyList<AdminSectorDto>>>;
