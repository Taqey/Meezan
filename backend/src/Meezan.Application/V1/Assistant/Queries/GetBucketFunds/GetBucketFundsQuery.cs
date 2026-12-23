using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Assistant;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Assistant.Queries.GetBucketFunds;

/// <summary>The first fund of a bucket and five alternatives, Shariah-compliant only when the user asked for that.</summary>
public sealed record GetBucketFundsQuery(string Bucket) : IRequest<ApiResponse<IReadOnlyList<FundPickDto>>>;
