using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Support.Commands.SendSupportMessage;

public sealed record SendSupportMessageCommand(SupportMessageBody Body) : IRequest<ApiResponse>;
