using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Market.Queries.Search;

/// <summary>Five of each, starting with names and codes that begin with the text.</summary>
public sealed record SearchQuery(string Text) : IRequest<ApiResponse<SearchDto>>;
