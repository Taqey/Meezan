using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;

namespace Meezan.Application.V1.Watch.Commands.DeleteAlert;

public sealed record DeleteAlertCommand(long Id) : IRequest<ApiResponse>, IChangesUserData;
