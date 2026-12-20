using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Funds.Listing.Queries.GetFundAssetManagers;

public sealed record GetFundAssetManagersQuery : IRequest<ApiResponse<List<FundAssetManagerOptionDto>>>;
