using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Support.Queries.GetAdminSupportMessages;

public sealed record GetAdminSupportMessagesQuery(
    string? Status = null,
    string? Topic = null,
    string? Q = null,
    int Page = 1,
    int PageSize = 20) : IRequest<ApiResponse<PageDto<AdminSupportMessageDto>>>;
