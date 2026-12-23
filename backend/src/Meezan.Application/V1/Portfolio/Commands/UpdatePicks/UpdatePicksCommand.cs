using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Portfolio.Commands.UpdatePicks;

/// <summary>The whole list. The user picks the stocks; the app never suggests one.</summary>
public sealed record UpdatePicksCommand(IReadOnlyList<string> Tickers) : IRequest<ApiResponse<PicksDto>>;
