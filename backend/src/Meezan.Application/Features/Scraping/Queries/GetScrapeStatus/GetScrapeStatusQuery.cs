using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Scraping.DTOs;

namespace Meezan.Application.Features.Scraping.Queries.GetScrapeStatus;

public record GetScrapeStatusQuery(string? JobKey = null) : IRequest<ApiResponse<ScrapeStatusResponseDto>>;
