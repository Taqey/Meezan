using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Jobs;

public sealed record JobDefinition(string Name, string DefaultSchedule, Func<IRequest<ApiResponse<SyncResultDto>>> Command);
