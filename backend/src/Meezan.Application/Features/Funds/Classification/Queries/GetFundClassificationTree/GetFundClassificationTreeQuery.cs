using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Classification.Dtos;

namespace Meezan.Application.Features.Funds.Classification.Queries.GetFundClassificationTree;

public sealed record GetFundClassificationTreeQuery : IRequest<ApiResponse<List<FundClassificationTreeDto>>>;
