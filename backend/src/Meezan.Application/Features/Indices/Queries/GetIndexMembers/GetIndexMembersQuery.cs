using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Indices.Queries.GetIndexMembers;

public sealed record GetIndexMembersQuery(string Code, int Page, int PageSize) : IRequest<ApiResponse<PageDto<AdminIndexMemberDto>>>;
