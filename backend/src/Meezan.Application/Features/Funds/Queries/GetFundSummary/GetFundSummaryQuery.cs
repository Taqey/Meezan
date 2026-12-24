using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Queries.GetFundSummary;

public sealed record GetFundSummaryQuery : IRequest<ApiResponse<AdminFundSummaryDto>>;
