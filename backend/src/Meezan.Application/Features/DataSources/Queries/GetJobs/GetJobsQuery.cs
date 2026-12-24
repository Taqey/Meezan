using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Queries.GetJobs;

public sealed record GetJobsQuery : IRequest<ApiResponse<IReadOnlyList<JobDto>>>;
