using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Dtos;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

public sealed record JobDefinition(string Name, string DefaultSchedule, Func<IRequest<ApiResponse<SyncResultDto>>> Command);
