using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Settings.Commands.UpdateGold;

/// <summary>The price of a gram of 21 by hand, until the job reads a newer one. The other karats follow from it.</summary>
public sealed record UpdateGoldCommand(int Karat, SaveGoldBody Body) : IRequest<ApiResponse>;
