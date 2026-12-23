using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetFundAbout;

public sealed record GetFundAboutQuery(string Code) : IRequest<ApiResponse<FundAboutDto>>;
