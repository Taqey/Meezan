using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Support.Commands.UpdateSupportMessageStatus;

public sealed record UpdateSupportMessageStatusCommand(long Id, string Status) : IRequest<ApiResponse>;
