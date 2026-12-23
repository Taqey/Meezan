using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.Search;

/// <summary>Five of each, starting with names and codes that begin with the text.</summary>
public sealed record SearchQuery(string Text) : IRequest<ApiResponse<SearchDto>>;
