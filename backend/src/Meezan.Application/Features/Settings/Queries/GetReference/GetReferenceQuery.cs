using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Settings.Queries.GetReference;

public sealed record GetReferenceQuery : IRequest<ApiResponse<AdminReferenceDto>>;
