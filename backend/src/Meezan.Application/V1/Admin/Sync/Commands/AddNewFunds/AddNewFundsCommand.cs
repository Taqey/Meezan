using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Commands.AddNewFunds;

/// <summary>Adds the funds of the source that we do not have, with their company and their prices. Their details follow with the next details run.</summary>
public sealed record AddNewFundsCommand : IRequest<ApiResponse<SyncResultDto>>;
