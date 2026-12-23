using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Admin.Indices.Commands.SetMember;

/// <summary>Adds the stock to the index, or changes its weight.</summary>
public sealed record SetIndexMemberCommand(string Code, string Ticker, decimal? WeightPct) : IRequest<ApiResponse>;
