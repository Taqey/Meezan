using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Indices.Commands.RemoveIndexMember;

public sealed record RemoveIndexMemberCommand(string Code, string Ticker) : IRequest<ApiResponse>;
