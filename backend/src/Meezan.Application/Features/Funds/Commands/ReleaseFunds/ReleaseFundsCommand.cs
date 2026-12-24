using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Funds.Commands.ReleaseFunds;

/// <summary>Gives funds back to the automatic choice. They stay where they are until the next import decides.</summary>
public sealed record ReleaseFundsCommand(IReadOnlyList<string> Codes) : IRequest<ApiResponse<ChangedCountDto>>;
