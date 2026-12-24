using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Portfolio.Common.Dtos;

namespace Meezan.Application.Features.Portfolio.Commands.UpdatePicks;

/// <summary>The whole list. The user picks the stocks; the app never suggests one.</summary>
public sealed record UpdatePicksCommand(IReadOnlyList<string> Tickers) : IRequest<ApiResponse<PicksDto>>;
