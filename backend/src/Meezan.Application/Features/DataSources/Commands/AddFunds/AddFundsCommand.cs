using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Commands.AddFunds;

/// <summary>Adds funds the check reported, by their codes, with their latest price. Older prices are not on the public pages.</summary>
/// <param name="EvenIfSame">Also those that are probably one of ours under another name.</param>
public sealed record AddFundsCommand(IReadOnlyList<string> Codes, bool EvenIfSame = false) : IRequest<ApiResponse<SyncResultDto>>;
