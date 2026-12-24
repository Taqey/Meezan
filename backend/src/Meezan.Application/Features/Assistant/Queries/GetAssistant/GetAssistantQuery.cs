using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Queries.GetAssistant;

public sealed record GetAssistantQuery : IRequest<ApiResponse<AssistantDto>>;
