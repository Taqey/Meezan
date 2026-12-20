using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Search;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Search.Queries.GlobalSearch;

public sealed record GlobalSearchQuery(string? Term) : IRequest<ApiResponse<PublicSearchResultDto>>;
