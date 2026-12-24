using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Commands.AssignFunds;

/// <summary>Puts funds in a category by hand. The import never changes a hand-made choice.</summary>
public sealed record AssignFundsCommand(string Slug, IReadOnlyList<string> Codes) : IRequest<ApiResponse<ChangedCountDto>>;
