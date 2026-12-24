using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Audit.Queries.GetAudit;

/// <summary>Who changed what in the admin.</summary>
public sealed record GetAuditQuery(string Entity, string? Id = null, int Page = 1, int PageSize = 20) : IRequest<ApiResponse<PageDto<AdminAuditDto>>>;
