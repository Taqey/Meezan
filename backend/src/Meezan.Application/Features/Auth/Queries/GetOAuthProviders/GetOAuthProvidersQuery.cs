using MediatR;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Queries.GetOAuthProviders;

public sealed record GetOAuthProvidersQuery : IRequest<List<OAuthProviderAvailabilityDto>>;
