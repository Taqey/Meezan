using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Funds.Commands.UpdateFund;

/// <summary>Replaces the fields the admin owns.</summary>
public sealed record UpdateFundCommand(string Code, SaveFundBody Body) : IRequest<ApiResponse>;
