using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Indices.Queries.GetMembers;

public sealed record GetIndexMembersQuery(string Code, int Page, int PageSize) : IRequest<ApiResponse<PageDto<AdminIndexMemberDto>>>;
