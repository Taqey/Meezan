using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Assistant.Queries.GetBucketFunds;

/// <summary>The first fund of a bucket and five alternatives, Shariah-compliant only when the user asked for that.</summary>
public sealed record GetBucketFundsQuery(string Bucket) : IRequest<ApiResponse<IReadOnlyList<FundPickDto>>>;
