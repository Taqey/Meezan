using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Commands.DeleteDecision;

public sealed record DeleteDecisionCommand(long Id) : IRequest<ApiResponse>;
