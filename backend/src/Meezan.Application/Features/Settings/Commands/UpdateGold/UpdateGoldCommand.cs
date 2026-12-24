using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Settings.Commands.UpdateGold;

/// <summary>The price of a gram that Zakat and the gold tools use.</summary>
public sealed record UpdateGoldCommand(int Karat, SaveGoldBody Body) : IRequest<ApiResponse>;
