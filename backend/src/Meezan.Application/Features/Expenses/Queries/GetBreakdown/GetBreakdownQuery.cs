using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Expenses.Common.Dtos;

namespace Meezan.Application.Features.Expenses.Queries.GetBreakdown;

/// <summary>One period of the statistics, named by its key, split by group or by the items of a group.</summary>
public sealed record GetBreakdownQuery(StatsUnit Unit, string Key, int? ParentId) : IRequest<ApiResponse<IReadOnlyList<BreakdownSliceDto>>>;
