using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Reference.Commands.UpdateGold;

/// <summary>The price of a gram that Zakat and the gold tools use.</summary>
public sealed record UpdateGoldCommand(int Karat, SaveGoldBody Body) : IRequest<ApiResponse>;
