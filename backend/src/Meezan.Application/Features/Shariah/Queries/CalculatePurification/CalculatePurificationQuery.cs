using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Shariah.Queries.CalculatePurification;

/// <summary>The rate comes from the source of the chosen method; a number nobody published is named, never guessed.</summary>
public sealed record CalculatePurificationQuery(PurificationBody Body) : IRequest<ApiResponse<PurificationDto>>;
