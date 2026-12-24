using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Reference.Commands.UpdateAssumption;

/// <summary>Only keys that exist can change: a new one would mean nothing to the calculations.</summary>
public sealed record UpdateAssumptionCommand(string Key, SaveAssumptionBody Body) : IRequest<ApiResponse>;
