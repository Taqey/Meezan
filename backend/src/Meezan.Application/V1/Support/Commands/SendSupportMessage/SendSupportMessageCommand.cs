using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Support.Commands.SendSupportMessage;

public sealed record SendSupportMessageCommand(SupportMessageBody Body) : IRequest<ApiResponse>;
