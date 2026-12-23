using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Admin.Indices.Commands.RemoveMember;

public sealed record RemoveIndexMemberCommand(string Code, string Ticker) : IRequest<ApiResponse>;
