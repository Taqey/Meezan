using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Shariah.DTOs;

namespace Meezan.Application.Features.Shariah.Commands.SeedShariahMap;

public record SeedShariahMapCommand(Dictionary<string, ShariahSeedItemDto>? Data = null) : IRequest<ApiResponse<SeedShariahMapResult>>;
