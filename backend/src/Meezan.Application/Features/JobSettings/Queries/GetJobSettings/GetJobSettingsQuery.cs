using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.JobSettings.Queries.GetJobSettings;

public record GetJobSettingsQuery() : IRequest<ApiResponse<Dictionary<string, bool>>>;
