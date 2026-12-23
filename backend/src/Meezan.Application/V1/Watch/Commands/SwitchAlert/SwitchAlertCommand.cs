using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;

namespace Meezan.Application.V1.Watch.Commands.SwitchAlert;

public sealed record SwitchAlertCommand(long Id, bool IsOn) : IRequest<ApiResponse>, IChangesUserData;
