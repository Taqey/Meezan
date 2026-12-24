using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetAdminFunds;

/// <summary>A category here means exactly that one, without what is below it.</summary>
public sealed record GetAdminFundsQuery(string? Q = null, string? Category = null, string? Manager = null, bool? Shariah = null, bool? Active = null, bool? NeedsReview = null, int Page = 1, int PageSize = 50) : IRequest<ApiResponse<PageDto<AdminFundRowDto>>>;
