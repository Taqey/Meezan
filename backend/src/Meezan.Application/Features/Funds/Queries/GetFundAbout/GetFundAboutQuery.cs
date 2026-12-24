using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Queries.GetFundAbout;

public sealed record GetFundAboutQuery(string Code) : IRequest<ApiResponse<FundAboutDto>>;
