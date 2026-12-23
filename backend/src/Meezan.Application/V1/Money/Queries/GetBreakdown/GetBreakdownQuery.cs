using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Queries.GetBreakdown;

/// <summary>One period of the statistics, named by its key, split by group or by the items of a group.</summary>
public sealed record GetBreakdownQuery(StatsUnit Unit, string Key, int? ParentId) : IRequest<ApiResponse<IReadOnlyList<BreakdownSliceDto>>>;
