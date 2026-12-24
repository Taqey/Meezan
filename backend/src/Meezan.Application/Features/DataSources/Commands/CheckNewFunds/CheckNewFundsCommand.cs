using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.CheckNewFunds;

/// <summary>Looks on the list page of the source for pages we do not know, opens only those, and reports each fund that is not ours once. It never adds a fund.</summary>
public sealed record CheckNewFundsCommand : IRequest<ApiResponse<SyncResultDto>>;
