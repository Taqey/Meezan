using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.AuditLogs.Queries.GetAudit;

/// <summary>Who changed what in the admin.</summary>
public sealed record GetAuditQuery(
    string? Entity = null,
    string? Id = null,
    string? Action = null,
    DateTime? From = null,
    DateTime? To = null,
    int Page = 1,
    int PageSize = 20) : IRequest<ApiResponse<PageDto<AdminAuditDto>>>;
