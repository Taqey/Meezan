using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Settings.Queries.GetPublicSettings;

public sealed record GetPublicSettingsQuery : IRequest<ApiResponse<Dictionary<string, string>>>;
