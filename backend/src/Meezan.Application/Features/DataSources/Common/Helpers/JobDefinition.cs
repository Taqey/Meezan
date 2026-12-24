using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <param name="CatchUp">How long after its time a run missed because the server was down still happens.</param>
public sealed record JobDefinition(string Name, string DefaultSchedule, Func<IRequest<ApiResponse<SyncResultDto>>> Command, TimeSpan CatchUp);
