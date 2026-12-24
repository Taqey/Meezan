using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Dashboard.Common.Dtos;

namespace Meezan.Application.Features.Dashboard.Queries.GetNotices;

/// <summary>What is worth telling the user now, without the kinds they turned off.</summary>
public sealed record GetNoticesQuery : IRequest<ApiResponse<IReadOnlyList<NoticeDto>>>;
