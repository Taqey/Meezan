using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Commands.UpdateManager;

public sealed record UpdateManagerCommand(string Code, SaveManagerBody Body) : IRequest<ApiResponse>;
