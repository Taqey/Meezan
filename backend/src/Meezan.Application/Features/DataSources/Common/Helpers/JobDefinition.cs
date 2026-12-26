using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <param name="CatchUp">How long after its time a run missed because the server was down still happens.</param>
/// <param name="DefaultEnabled">Whether the job is enabled by default when no explicit setting exists in JobSettings.</param>
public sealed record JobDefinition(string Name, string DefaultSchedule, Func<IRequest<ApiResponse<SyncResultDto>>> Command, TimeSpan CatchUp, bool DefaultEnabled = false);
