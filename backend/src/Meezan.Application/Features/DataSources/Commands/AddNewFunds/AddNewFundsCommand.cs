using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.AddNewFunds;

/// <summary>Adds the funds of the source that we do not have, with their company and their prices. Their details follow with the next details run.</summary>
public sealed record AddNewFundsCommand : IRequest<ApiResponse<SyncResultDto>>;
