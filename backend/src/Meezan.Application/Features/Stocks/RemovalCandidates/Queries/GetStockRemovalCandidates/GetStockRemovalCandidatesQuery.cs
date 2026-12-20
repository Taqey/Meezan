using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Stocks.RemovalCandidates.DTOs;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Queries.GetStockRemovalCandidates;

public sealed record GetStockRemovalCandidatesQuery : IRequest<ApiResponse<List<RemovalCandidateDto>>>;
