using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Commands.SaveShariahOverrides;

public sealed record SaveShariahOverridesCommand(string Ticker, SaveShariahOverridesRequest Request)
    : IRequest<ApiResponse<ShariahOverridesDto>>;
