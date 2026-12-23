using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Watch.Commands.AddAlert;

public sealed record AddAlertCommand(AlertBody Body) : IRequest<ApiResponse<IdDto>>, IChangesUserData;
