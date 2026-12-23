using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Assistant.Commands.DeleteDecision;

public sealed record DeleteDecisionCommand(long Id) : IRequest<ApiResponse>;
