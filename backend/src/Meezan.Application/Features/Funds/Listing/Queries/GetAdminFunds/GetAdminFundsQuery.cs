namespace Meezan.Application.Features.Funds.Listing.Queries.GetAdminFunds;

using MediatR;
using Meezan.Application.Common.Models.Response;

public record GetAdminFundsQuery(
    string? Search,
    string? Type,
    int Page,
    int PageSize) : IRequest<ApiResponse<AdminFundsResultDto>>;
