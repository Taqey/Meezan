using Meezan.Application.Abstractions.Messaging;
using Meezan.Application.Common.Interfaces.Queries.Search;

namespace Meezan.Application.Features.Search.Queries.GlobalSearch;

public sealed record GlobalSearchQuery(string? Term) : IQuery<PublicSearchResultDto>;
