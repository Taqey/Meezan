using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Profile.Commands.UpdateHolding;

public sealed record UpdateHoldingCommand(
    int Id,
    string Bucket,
    string AssetName,
    decimal CurrentValueEgp,
    string? Notes) : IRequest<ApiResponse<UserHoldingDto>>;
