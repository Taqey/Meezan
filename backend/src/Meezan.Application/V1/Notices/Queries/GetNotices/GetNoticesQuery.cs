using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Notices.Queries.GetNotices;

/// <summary>What is worth telling the user now, without the kinds they turned off.</summary>
public sealed record GetNoticesQuery : IRequest<ApiResponse<IReadOnlyList<NoticeDto>>>;
