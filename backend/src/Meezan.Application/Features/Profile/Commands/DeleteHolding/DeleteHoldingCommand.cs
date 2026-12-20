using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Profile.Commands.DeleteHolding;

public sealed record DeleteHoldingCommand(int Id) : IRequest<ApiResponse>;
