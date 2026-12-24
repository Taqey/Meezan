using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Commands.ReleaseFunds;

/// <summary>Gives funds back to the automatic choice. They stay where they are until the next import decides.</summary>
public sealed record ReleaseFundsCommand(IReadOnlyList<string> Codes) : IRequest<ApiResponse<ChangedCountDto>>;
