using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Funds.Commands.AssignFunds;

/// <summary>Puts funds in a category by hand. The import never changes a hand-made choice.</summary>
public sealed record AssignFundsCommand(string Slug, IReadOnlyList<string> Codes) : IRequest<ApiResponse<ChangedCountDto>>;
