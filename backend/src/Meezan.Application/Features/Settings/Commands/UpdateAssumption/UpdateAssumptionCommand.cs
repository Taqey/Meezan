using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Settings.Commands.UpdateAssumption;

/// <summary>Only keys that exist can change: a new one would mean nothing to the calculations.</summary>
public sealed record UpdateAssumptionCommand(string Key, SaveAssumptionBody Body) : IRequest<ApiResponse>;
