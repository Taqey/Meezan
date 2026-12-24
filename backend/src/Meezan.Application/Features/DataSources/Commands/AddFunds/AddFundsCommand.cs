using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.AddFunds;

/// <summary>Adds funds of the source by their codes, with all their prices.</summary>
/// <param name="EvenIfSame">Also those that are probably one of ours under another name.</param>
public sealed record AddFundsCommand(IReadOnlyList<string> Codes, bool EvenIfSame = false) : IRequest<ApiResponse<SyncResultDto>>;
