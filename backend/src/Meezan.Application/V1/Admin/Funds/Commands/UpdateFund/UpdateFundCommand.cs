using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Commands.UpdateFund;

/// <summary>Replaces the fields the admin owns.</summary>
public sealed record UpdateFundCommand(string Code, SaveFundBody Body) : IRequest<ApiResponse>;
